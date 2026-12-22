# Designing Use Cases with Eluvion

How to decompose a use case into objects, how to name the parts, and which
principle from Clean Code, SOLID, Clean Architecture and Elegant Objects each
decision rests on.

Read [README.md](README.md) for the primitives and [DESIGN_GUIDE.md](DESIGN_GUIDE.md)
for the short rules first. Every example below is invented for this guide and
compiles against the current API.

```csharp
using Eluvion;
using Eluvion.Seed;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Eluvion.Flow;
```

---

## 1. The model

Four primitives, each an interface with exactly one behaviour method:

| Primitive | Signature | Role |
|---|---|---|
| `ISeed<T>` | `Task<T> Yield()` | Origin; exactly one value |
| `ICraft<TIn,TOut>` | `Task<TOut> Yield(TIn)` | Transformation; carries the logic |
| `IEffect<T>` | `Task Act(T)` | Acts outward; the value travels on |
| `ITrigger` | `Task Fire()` | Fires on its own; the value stays idle |

`IFlow<T>` adds `IAsyncEnumerable<T> Yield(ct)` for 0..n values.

Each of these interfaces also carries `Craft`, `Effect` and `Trigger` as
combinators. A call wraps what came before and returns a new object:

```csharp
var chain =
    orderId.AsSeed()                        // AsSeed<OrderId>
        .Craft(new OrderFromRepo(orders))   // CraftedSeed<OrderId, Order>
        .Effect(new ReservedStock(ledger)); // SeedLink<Order>
```

The type of the chain is the structure of the chain: every step stays a named
object you can hold, test and replace. The work starts at `Yield()`.

---

## 2. The design process

Five steps, worked through on the use case *approve an order*.

### Step 1 — Write the use case as one sentence

> An incoming approval loads the order, checks the customer's credit limit,
> reserves stock, stores the order as approved and wakes the warehouse.

### Step 2 — Isolate the verbs

`load` · `check` · `reserve` · `mark as approved` · `store` · `wake`

### Step 3 — Give each verb its primitive

The question is always the same: **what comes out the other end?**

| Verb | Result | Primitive |
|---|---|---|
| a request body arrives | `ApproveOrder` | `ISeed` |
| load | another type (`Order`) | `ICraft` |
| check | the same value, or an exception | `IEffect` |
| reserve | the same value | `IEffect` |
| mark as approved | another type (`ApprovedOrder`) | `ICraft` |
| store | the same value | `IEffect` |
| wake | the value stays idle | `ITrigger` |

The rule as a table:

```
The value changes type or content      → Craft
The world outside changes              → Effect
Something fires, the value stays idle  → Trigger
A value comes into being               → Seed
Many values come into being            → Flow
```

### Step 4 — Name the result

| Write | Because |
|---|---|
| `OrderFromRepo` over `OrderLoader` | An object *is* something |
| `WithinCreditLimit` over `CheckCreditLimit` | The state it establishes |
| `ReservedStock` over `ReserveStock` | The state it establishes |
| `InOrderRepo` over `SaveOrder` | Where the value lives afterwards |
| `WarehouseNotification` over `NotifyWarehouse` | The thing, rather than the act |

Naming patterns: `WithX` (enriched) · `AsX` (converted) · `InX` (state
after an effect) · `XFromY` (origin) · `Xing` / plural (a set) ·
`XNotification` (a trigger).

### Step 5 — Write the type chain, then the code

```
ApproveOrder → Order → Order → Order → ApprovedOrder → ApprovedOrder → ()
   Seed        Craft   Effect  Effect      Craft          Effect     Trigger
```

```csharp
var approved =
    await new FromJson<ApproveOrder>(body)
        .Craft(new OrderFromRepo(orders))
        .Effect(new WithinCreditLimit(credit))
        .Effect(new ReservedStock(ledger))
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders))
        .Trigger(new WarehouseNotification(warehouse))
        .Yield();
```

The steps themselves:

```csharp
public sealed class OrderFromRepo(IOrders orders)
    : CraftEnvelope<ApproveOrder, Order>(cmd => orders.Single(cmd.OrderId));

public sealed class WithinCreditLimit(ICreditLine credit)
    : EffectEnvelope<Order>(async order =>
    {
        var open = await credit.Open(order.CustomerId);
        if (open < order.Total)
            throw new CreditLimitExceeded(order.CustomerId, order.Total, open);
    });

public sealed class ReservedStock(IStockLedger ledger)
    : EffectEnvelope<Order>(order => ledger.Reserve(order.Lines));

public sealed class AsApproved(ApproverId approver)
    : CraftEnvelope<Order, ApprovedOrder>(order => new ApprovedOrder(order, approver));

public sealed class InOrderRepo(IOrders orders)
    : EffectEnvelope<ApprovedOrder>(orders.Save);

public sealed class WarehouseNotification(IWarehouse warehouse)
    : TriggerEnvelope(warehouse.Wake);
```

Six classes, one constructor argument each, each testable on its own, and
`ReservedStock` and `InOrderRepo` are available to every further use case from
now on.

### Decisions live in the cardinality

A condition is a statement about *how many* values there are, and that number
lives in the type. Three shapes cover it.

**a) Choosing between origins → `SeedSwitch`**

```csharp
var order = await new SeedSwitch<Order>(
        (() => actor.Owns(orderId), new OrderByIdFromRepo(orderId, orders)),
        (() => actor.IsSupervisor,  new OrderFromAudit(orderId, audit))
    ).Yield();
```

`SeedSwitch` takes the first case whose fact holds. When every case passes, it
throws, so the caller receives either a value or an exception.

**b) Zero or one value → `IOptional<T>` through a flow**

```csharp
// "Is there an open claim?" answered as a 0..1 value
public sealed class OpenClaims(IClaims claims)
    : CraftEnvelope<CustomerId, IEnumerable<Claim>>(claims.Open);

var claim = await customerId.AsSeed()
    .Craft(new OpenClaims(claims))   // ISeed<IEnumerable<Claim>>
    .Spread()                        // IFlow<Claim>
    .FirstOf()                       // ISeed<IOptional<Claim>>
    .Yield();

if (claim.Has()) { /* here, at the edge, after the flow has finished */ }
```

**c) Zero to n values → `IFlow<T>`**

```csharp
await customerId.AsSeed()
    .Craft(new OpenClaims(claims))          // ISeed<IEnumerable<Claim>>
    .Spread()                               // IFlow<Claim>  — per claim from here
    .Craft(new WithLatestMessage())
    .Effect(new InClaimIndex(index))
    .Drained()                              // ISeed<IEnumerable<Claim>>
    .Yield();
```

A filter is a transformation to a smaller `IEnumerable<T>`, and it carries a
name like every other step:

```csharp
public sealed class Overdue(TimeProvider clock)
    : CraftEnvelope<IEnumerable<Claim>, IEnumerable<Claim>>(claims =>
        claims.Where(c => c.Due < clock.GetUtcNow()));
```

---

## 3. Clean Code and SOLID

### 3.1 Single Responsibility — one reason to change per class

A handler method has as many reasons to change as it has lines. Every schema
change, every new index and every extra notification lands in the same file:

```csharp
// one file, five reasons to change
public async Task<ApprovedOrder> Approve(string body, ApproverId approver)
{
    var cmd    = JsonSerializer.Deserialize<ApproveOrder>(body);
    var order  = await orders.Single(cmd.OrderId);
    var open   = await credit.Open(order.CustomerId);
    if (open < order.Total) throw new CreditLimitExceeded(/* … */);
    await ledger.Reserve(order.Lines);
    var result = new ApprovedOrder(order, approver);
    await orders.Save(result);
    await warehouse.Wake();
    return result;
}
```

Decomposed, each responsibility owns a file. `ReservedStock` changes when stock
keeping changes, and that is the whole list:

```csharp
public sealed class ReservedStock(IStockLedger ledger)
    : EffectEnvelope<Order>(order => ledger.Reserve(order.Lines));
```

The order of the steps is itself a responsibility, and it belongs to exactly one
object: the chain. A reordering touches the chain alone.

**The test:** the class name says what it is in one noun phrase.
`ReservedStock` passes. `ValidatedAndStoredOrder` describes two classes.

### 3.2 Open/Closed — extend by wrapping

A decorator takes an object of an interface and returns an object of the same
interface, so every step and every chain grows from the outside.

A metrics decorator that fits *any* `IEffect<T>`:

```csharp
public sealed class Timed<T>(string name, IMetrics metrics, IEffect<T> origin)
    : EffectEnvelope<T>(async value =>
    {
        var started = Stopwatch.GetTimestamp();
        await origin.Act(value);
        metrics.Record(name, Stopwatch.GetElapsedTime(started));
    });
```

It goes into the chain while `ReservedStock` stays as it is:

```csharp
.Effect(new Timed<Order>("stock.reserve", metrics, new ReservedStock(ledger)))
```

The same shape for a transformation — a cache around any `ICraft`:

```csharp
public sealed class Cached<TIn, TOut>(ICache cache, ICraft<TIn, TOut> origin)
    : CraftEnvelope<TIn, TOut>(async value =>
        await cache.Get(value, () => origin.Yield(value)));
```

```csharp
.Craft(new Cached<CustomerId, CreditLine>(cache, new CreditFromApi(http)))
```

And for a trigger that should run beside the chain:

```csharp
public sealed class Detached(ILogger log, ITrigger origin)
    : TriggerEnvelope(() => Task.Run(async () =>
    {
        try { await origin.Fire(); }
        catch (Exception ex) { log.LogError(ex, "detached trigger failed"); }
    }));
```

```csharp
.Trigger(new Detached(log, new WarehouseNotification(warehouse)))
```

Three extensions, and the existing code stands untouched.

### 3.3 Liskov Substitution — every step fits every position of its type

All implementations of a primitive are interchangeable, because the interface
states one postcondition: *deliver a `TOut`*. A class derived from an
`…Envelope` keeps that postcondition as it is.

```csharp
ICraft<Order, ApprovedOrder> step = new AsApproved(approver);
step = new Cached<Order, ApprovedOrder>(cache, step);                           // decorator
step = new AsCraft<Order, ApprovedOrder>(o => new ApprovedOrder(o, approver));  // lambda
// every assignment stays valid at the same chain position
```

A step whose result is sometimes absent states that in its type:

```csharp
// the postcondition: a customer, or an empty optional saying so
public sealed class CustomerOfOrder(ICustomers customers)
    : CraftEnvelope<Order, IOptional<Customer>>(async o =>
        await customers.Find(o.CustomerId) is { } found
            ? new OptFull<Customer>(found)
            : new OptEmpty<Customer>());
```

When the use case requires a customer, the step says so by throwing:

```csharp
public sealed class CustomerOfOrder(ICustomers customers)
    : CraftEnvelope<Order, Customer>(async o =>
        await customers.Find(o.CustomerId) is { } found
            ? found
            : throw new UnknownCustomer(o.CustomerId));
```

Both shapes are honest about what the caller receives.

### 3.4 Interface Segregation — one role per class

The four primitives *are* the segregation: a class implements exactly one of
them. A class that would carry two roles is two classes.

The library ships the bridges, so one role per class is always enough:

```csharp
// an effect at a craft position: Unchanged<T> turns T→() into T→T
ICraft<Order, Order> asCraft = new Unchanged<Order>(new ReservedStock(ledger));

// a craft at an effect position: CraftAsEffect discards the result
IEffect<Order> asEffect = new CraftAsEffect<Order, Customer>(new CustomerOfOrder(customers));

// an effect before a transformation, as one object
ICraft<Order, ApprovedOrder> checkedAndApproved =
    new Effected<Order, ApprovedOrder>(new WithinCreditLimit(credit), new AsApproved(approver));

// a trigger before a transformation
ICraft<Order, ApprovedOrder> announcedAndApproved =
    new Triggered<Order, ApprovedOrder>(new WarehouseNotification(warehouse), new AsApproved(approver));
```

.NET's own contracts (`IDisposable`, `IEquatable`, `IEnumerable`) stand outside
this count, because they are framework functionality rather than a role in this
library.

### 3.5 Dependency Inversion — a step knows its own abstraction

Each step receives its dependency through the constructor, as an interface that
the use case layer owns:

```csharp
// the port belongs to the use case
public interface IStockLedger { Task Reserve(IEnumerable<OrderLine> lines); }

public sealed class ReservedStock(IStockLedger ledger)
    : EffectEnvelope<Order>(order => ledger.Reserve(order.Lines));
```

The chain itself depends on `ISeed`, `ICraft`, `IEffect` and `ITrigger` alone.
The concrete types meet at the composition root:

```csharp
// adapter layer: the one place that knows SQL
public sealed class SqlStockLedger(NpgsqlConnection db) : IStockLedger { /* … */ }

// composition root
app.MapPost("/orders/{id}/approval", async (string id, string body, ApproverId approver) =>
    await new FromJson<ApproveOrder>(body)
        .Craft(new OrderFromRepo(orders))
        .Effect(new ReservedStock(new SqlStockLedger(db)))
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders))
        .Yield());
```

### 3.6 Command-Query Separation — carried by the type

`ICraft` is the query: it delivers a value. `IEffect` and `ITrigger` are the
commands: they deliver a `Task`. The signature holds the separation in place.

```csharp
// query: reads and returns
public sealed class OrderFromRepo(IOrders orders)
    : CraftEnvelope<ApproveOrder, Order>(cmd => orders.Single(cmd.OrderId));

// command: writes
public sealed class InOrderRepo(IOrders orders)
    : EffectEnvelope<ApprovedOrder>(orders.Save);
```

A step that writes and also returns the value it wrote blurs the two:

```csharp
// a command dressed as a query: the return value repeats the input
public sealed class StoredOrder(IOrders orders)
    : CraftEnvelope<Order, Order>(async o => { await orders.Save(o); return o; });
```

Two cases replace it, depending on what the write produces:

```csharp
// (a) the write hands back the same value → Effect
.Effect(new InOrderRepo(orders))

// (b) the write produces a new value (an assigned id, a version) → Craft, named for it
public sealed class AsPersistedOrder(IOrders orders)
    : CraftEnvelope<Order, PersistedOrder>(async o => new PersistedOrder(o, await orders.Insert(o)));
```

The guide: when the result is visible in the type, it is a query.

### 3.7 One level of abstraction per unit (SLAP)

Every line of a chain reads at the same height — use case vocabulary. Each step
keeps its technique behind its name.

```csharp
// three heights in four lines: serialization, LINQ, domain
await body.AsSeed()
    .Craft(b => JsonSerializer.Deserialize<ApproveOrder>(b))
    .Craft(cmd => orders.Single(cmd.OrderId))
    .Craft(o => o.Lines.Where(l => l.Quantity > 0).ToList())
    .Effect(new ReservedStock(ledger))
    .Yield();
```

```csharp
// one height: each technique sits behind a name
await new FromJson<ApproveOrder>(body)
    .Craft(new OrderFromRepo(orders))
    .Craft(new WithoutEmptyLines())
    .Effect(new ReservedStock(ledger))
    .Yield();
```

The lambda form (`.Craft(o => …)`) serves plumbing one-liners. Once a line
carries domain meaning, it becomes a class.

### 3.8 Arguments carry values, variants carry objects

A `bool` in a constructor holds a second object inside the first one:

```csharp
// two behaviours in one class, selected at construction
public sealed class InOrderRepo(IOrders orders, bool alsoIndex) : EffectEnvelope<ApprovedOrder>(/* … */);
.Effect(new InOrderRepo(orders, alsoIndex: true))
```

Two steps put both behaviours in the chain, where they are readable:

```csharp
.Effect(new InOrderRepo(orders))
.Effect(new InOrderIndex(index))
```

And when the difference really is a variant, two chains and one selection carry
it:

```csharp
var persisted = await new SeedSwitch<ApprovedOrder>(
        (() => tenant.SearchEnabled, approved.Effect(new InOrderIndex(index))),
        (() => true,                 approved)
    ).Yield();
```

### 3.9 Failure arrives as an exception, outcomes arrive as values

A step delivers its result or throws.

```csharp
public sealed class WithinCreditLimit(ICreditLine credit)
    : EffectEnvelope<Order>(async order =>
    {
        var open = await credit.Open(order.CustomerId);
        if (open < order.Total)
            throw new CreditLimitExceeded(order.CustomerId, order.Total, open);
    });
```

When the second case belongs to the domain — it gets stored, forwarded or
answered — it is a value. Then it lives in a union and `Cases` handles it:

```csharp
public sealed class ApprovalOutcome(ICreditLine credit)
    : CraftEnvelope<Order, OneOf<Approvable, Declined>>(async order =>
        await credit.Open(order.CustomerId) >= order.Total
            ? new Approvable(order)
            : new Declined(order, "credit limit"));

await new FromJson<ApproveOrder>(body)
    .Craft(new OrderFromRepo(orders))
    .Craft(new ApprovalOutcome(credit))
    .Effect(new Cases<Approvable, Declined>(
        approvable => new InApprovalQueue(queue),
        declined   => new InDeclineLog(log)
    ))
    .Yield();
```

The rule: an exception for the unexpected, a union for the expected.

### 3.10 Tell, don't ask

A step receives the value and acts on it. The caller states the sequence and
the steps decide inside themselves.

```csharp
// the caller asks, then decides on the step's behalf
var check = new CreditCheck(credit);
if (!await check.IsValid(order)) throw new CreditLimitExceeded(/* … */);
await ledger.Reserve(order.Lines);
```

```csharp
// the caller tells
await order.AsSeed()
    .Effect(new WithinCreditLimit(credit))
    .Effect(new ReservedStock(ledger))
    .Yield();
```

### 3.11 Law of Demeter — a step receives exactly what it uses

```csharp
// the step walks through a foreign object graph to find its inputs
public sealed class ReservedStock(IStockLedger ledger)
    : EffectEnvelope<RequestContext>(ctx =>
        ledger.Reserve(ctx.Session.User.Tenant.Warehouse.Id, ctx.Body.Order.Lines));
```

```csharp
// an earlier step supplies what the later one uses
public sealed class WithWarehouse(ITenants tenants)
    : CraftEnvelope<(Order order, TenantId tenant), (Order order, WarehouseId warehouse)>(
        async value => (value.order, await tenants.Warehouse(value.tenant)));

public sealed class ReservedStock(IStockLedger ledger)
    : EffectEnvelope<(Order order, WarehouseId warehouse)>(
        value => ledger.Reserve(value.warehouse, value.order.Lines));
```

The tuple in the chain is deliberate: it shows what the next step requires.
Once a tuple grows past two or three fields, it becomes a record.

### 3.12 DRY — and where repetition is right

A step is the smallest reusable unit, so anything expressible generically is:

```csharp
public sealed class InRepo<T>(IRepo<T> repo) : EffectEnvelope<T>(repo.Save);

public sealed class Published<TEvent>(IEventBus bus, TEvent payload)
    : TriggerEnvelope(() => bus.Publish(payload));
```

```csharp
.Effect(new InRepo<ApprovedOrder>(orders))
.Effect(new InRepo<Shipment>(shipments))
.Trigger(new Published<OrderApproved>(bus, new OrderApproved(id)))
```

The converse holds as well: two steps with the same body and different meanings
stay two classes. `ReservedStock` and `BlockedStock` may share a line today and
will diverge tomorrow. Keeping them apart keeps both names.

---

## 4. Clean Architecture

### 4.1 The Dependency Rule — dependencies point inward

```
HTTP / messaging / CLI      → knows the use case
    use case (Seed/Craft/Effect/Trigger)  → knows the domain and its own ports
        domain (Order, ApprovedOrder)     → stands alone
adapters (SQL, HTTP client) → implement the use case's ports
```

A step imports domain types and its own ports:

```csharp
// this step reaches into the web framework, which pins the use case to HTTP
public sealed class OrderFromRequest(HttpRequest req)
    : SeedEnvelope<Order>(async () => await req.ReadFromJsonAsync<Order>());

// the edge hands over text, and the use case reads text
new FromJson<ApproveOrder>(body)      // body: string
```

### 4.2 The use case is the interactor, the chain is its control flow

In classic Clean Architecture an interactor is a class with an `Execute` method
whose body holds the control flow as a procedure. Here the control flow is
itself an object, which makes it readable, decomposable and replaceable.

```csharp
public sealed class ApprovedOrderUseCase(
    string body, IOrders orders, IStockLedger ledger, ICreditLine credit, ApproverId approver
) : SeedEnvelope<ApprovedOrder>(
    new FromJson<ApproveOrder>(body)
        .Craft(new OrderFromRepo(orders))
        .Effect(new WithinCreditLimit(credit))
        .Effect(new ReservedStock(ledger))
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders))
);
```

The use case is itself an `ISeed<ApprovedOrder>`, so it fits every position a
seed fits and takes decorators from outside:

```csharp
public sealed class Measured<T>(string name, IMetrics metrics, ISeed<T> origin)
    : SeedEnvelope<T>(async () =>
    {
        var started = Stopwatch.GetTimestamp();
        var value = await origin.Yield();
        metrics.Record(name, Stopwatch.GetElapsedTime(started));
        return value;
    });

await new Measured<ApprovedOrder>("order.approve", metrics, useCase).Yield();
```

### 4.3 Boundaries — a crossing is a named step

Between two layers sits a `Craft` with a name:

```csharp
public sealed class AsApproveOrder()                       // HTTP DTO → command
    : CraftEnvelope<ApproveOrderRequest, ApproveOrder>(r =>
        new ApproveOrder(new OrderId(r.OrderId), r.Comment));

public sealed class AsApprovalResponse(TimeProvider clock) // domain → HTTP DTO
    : CraftEnvelope<ApprovedOrder, ApprovalResponse>(a =>
        new ApprovalResponse(a.Order.Id.Value, clock.GetUtcNow()));
```

```csharp
var response = await new FromJson<ApproveOrderRequest>(body)
    .Craft(new AsApproveOrder())        // edge → inside
    .Craft(new OrderFromRepo(orders))
    .Craft(new AsApproved(approver))
    .Effect(new InOrderRepo(orders))
    .Craft(new AsApprovalResponse(clock))  // inside → edge
    .Yield();
```

The DTO stays at the edge and the entity stays inside.

### 4.4 Humble Object — the edge builds and yields

Controllers, consumers and schedulers build a seed and call `Yield()`. That
keeps them thin enough to leave untested.

```csharp
app.MapPost("/orders/{id}/approval", async (string id, string body, ApproverId approver) =>
    Results.Ok(await new ApprovedOrderUseCase(body, orders, ledger, credit, approver).Yield()));
```

```csharp
public sealed class ApprovalConsumer(IBus bus, IOrders orders, IStockLedger ledger)
{
    public async Task Consume(CancellationToken ct)
    {
        var flow = bus.Observe<ApproveOrder>("approvals").AsFlow()
            .Craft(new OrderFromRepo(orders))
            .Effect(new ReservedStock(ledger));

        await foreach (var _ in flow.Yield(ct)) { }
    }
}
```

The same steps serve HTTP and a queue: the transport is an `ISeed` or an
`IFlow`, and the use case stays as it is.

### 4.5 Entities stay plain

`Order` and `ApprovedOrder` are records that know the domain alone.
The transformation lives in the step, which keeps the domain portable and free
of a dependency on this library.

```csharp
public sealed record Order(OrderId Id, CustomerId CustomerId, Money Total, IEnumerable<OrderLine> Lines);
public sealed record ApprovedOrder(Order Order, ApproverId By);
```

---

## 5. Elegant Objects

### 5.1 Names describe results

An object is a thing, so its name is a noun phrase for what it is or what state
it establishes:

```csharp
// WithinCreditLimit        rather than OrderValidator
// ReservedStock            rather than StockReserver
// AsApproveOrder           rather than OrderMapper
// WarehouseNotification    rather than NotificationSender
// OrderFromRepo            rather than OrderRepositoryHelper
```

### 5.2 Immutable

Every step is `sealed`, holds its constructor parameters and computes in its
behaviour method:

```csharp
// state between two calls: the second Act sees what the first left behind
public sealed class ReservedStock : EffectEnvelope<Order>
{
    private int reserved;
    public ReservedStock(IStockLedger ledger) : base(async o => { reserved++; /* … */ }) { }
}
```

```csharp
// the counter lives where state belongs
public sealed class ReservedStock(IStockLedger ledger, IMetrics metrics)
    : EffectEnvelope<Order>(async order =>
    {
        await ledger.Reserve(order.Lines);
        metrics.Increment("stock.reserved");
    });
```

This one matters beyond style: the library leaves synchronization to the
caller. An immutable step is reusable and safe to share across concurrent
chains.

### 5.3 Constructors assign, methods compute

The constructor takes arguments and passes them on. The work happens in
`Yield` / `Act` / `Fire`.

```csharp
// the constructor blocks on a task while the chain is still being built
public sealed class OrderFromRepo : CraftEnvelope<ApproveOrder, Order>
{
    public OrderFromRepo(IOrders orders, OrderId id)
        : base(_ => orders.Single(id).Result) { }
}
```

```csharp
// the lambda is the behaviour; it runs when Yield runs
public sealed class OrderFromRepo(IOrders orders)
    : CraftEnvelope<ApproveOrder, Order>(cmd => orders.Single(cmd.OrderId));
```

This is why building a chain costs allocations alone, and why a chain built in
a branch that turns out unused costs exactly those allocations.

### 5.4 Absence lives in the type

At the edges of a flow absence is an `IOptional<T>`; inside it is cardinality.

```csharp
// (a) absence as a value the caller can inspect
public sealed class CustomerOfOrder(ICustomers c)
    : CraftEnvelope<Order, IOptional<Customer>>(async o =>
        await c.Find(o.CustomerId) is { } found
            ? new OptFull<Customer>(found) : new OptEmpty<Customer>());

// (b) absence as the end of the use case
public sealed class CustomerOfOrder(ICustomers c)
    : CraftEnvelope<Order, Customer>(async o =>
        await c.Find(o.CustomerId) is { } found
            ? found
            : throw new UnknownCustomer(o.CustomerId));
```

An optional constructor parameter is the same question in another place: a
dependency that may be absent becomes a second chain or a second step.

### 5.5 One method, the one in the interface

A step exposes its behaviour method. An intermediate result is a value *in the
flow* rather than state *in the step*:

```csharp
// a property invites a caller to read the step's insides
public sealed class WithinCreditLimit(ICreditLine credit) : EffectEnvelope<Order>(/* … */)
{
    public Money OpenCredit { get; private set; }
}
```

```csharp
// the intermediate result travels in the flow, visible in the type
public sealed class WithOpenCredit(ICreditLine credit)
    : CraftEnvelope<Order, (Order order, Money open)>(async o =>
        (o, await credit.Open(o.CustomerId)));
```

### 5.6 Behaviour lives in a class — and the smarts wrap

A static method carries behaviour that lives outside any object, beyond the
reach of decoration and replacement. The `…Smarts` extensions stay clear of
that because their body is exactly one `new`:

```csharp
public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
    this ISeed<TSeed> origin, Func<TSeed, TCrafted> valueAsCrafted
) => origin.Craft(new AsCraft<TSeed, TCrafted>(valueAsCrafted));
```

The behaviour sits in `AsCraft`, which is decorable, replaceable and testable.
Your own extensions follow the same rule:

```csharp
// wraps and returns
public static partial class OrderSmarts
{
    public static ISeed<ApprovedOrder> Approved(this ISeed<Order> origin, ApproverId by) =>
        origin.Craft(new AsApproved(by));
}

// decides, so the decision sits beyond decoration and replacement
public static ISeed<Order> MaybeApproved(this ISeed<Order> origin, bool approve) =>
    approve ? origin.Craft(new AsApproved(/* … */)) : origin;
```

### 5.7 Decoration instead of inheritance

Inheritance goes to an `…Envelope` and stops there, which is delegation.
Behaviour changes by wrapping:

```csharp
// a hierarchy where the subclass rewrites what the base class promised
public class StockEffect : IEffect<Order> { protected virtual Task Reserve(Order o) => /* … */; }
public sealed class BulkStockEffect : StockEffect { protected override Task Reserve(Order o) => /* … */; }
```

```csharp
// two classes and one composition
public sealed class ReservedStock(IStockLedger ledger) : EffectEnvelope<Order>(/* … */);
public sealed class ReservedBulkStock(IBulkLedger ledger) : EffectEnvelope<Order>(/* … */);

public sealed class Retried<T>(int attempts, IEffect<T> origin)
    : EffectEnvelope<T>(async value =>
    {
        for (var left = attempts; ; left--)
        {
            try { await origin.Act(value); return; }
            catch when (left > 1) { }
        }
    });

.Effect(new Retried<Order>(3, new ReservedStock(ledger)))
```

Every class is `sealed`, and extension happens from outside.

### 5.8 A case distinction over types is a union

```csharp
// the step inspects runtime types and holds a default branch for the rest
public sealed class InOutcomeStore(IStore store) : EffectEnvelope<object>(o =>
    o switch
    {
        Approvable a => store.Queue(a),
        Declined d   => store.Log(d),
        _            => throw new ArgumentException()
    });
```

```csharp
// the union lists the cases, and the compiler checks that each has its effect
.Effect(new Cases<Approvable, Declined>(
    approvable => new InApprovalQueue(queue),
    declined   => new InDeclineLog(log)
))
```

`Cases` hands each case its concrete type, so the effect of a case is an ordinary
`IEffect<Approvable>` and testable on its own.

### 5.9 Few dependencies per step

Four constructor arguments is the ceiling, and it reads as a measurement: a
step with six dependencies is a chain wearing a class.

```csharp
// six dependencies describe a use case
public sealed class ApprovedOrder(
    IOrders orders, IStockLedger ledger, ICreditLine credit,
    ISearchIndex index, IEventBus bus, IWarehouse warehouse
) : CraftEnvelope<ApproveOrder, Order>(/* … */);
```

```csharp
// six dependencies, six steps, one chain
new FromJson<ApproveOrder>(body)
    .Craft(new OrderFromRepo(orders))
    .Effect(new WithinCreditLimit(credit))
    .Effect(new ReservedStock(ledger))
    .Effect(new InOrderIndex(index))
    .Trigger(new Published<OrderApproved>(bus, new OrderApproved(id)))
    .Trigger(new WarehouseNotification(warehouse))
```

The constructor argument count of a step is the most reliable sign that the
decomposition has further to go. The ceiling counts for steps; a use case
object (§4.2) collects the dependencies of its whole chain and sits above it.

### 5.10 Fail fast, and make tolerance visible

A step checks its preconditions and throws right there:

```csharp
public sealed class AsApproved(ApproverId approver)
    : CraftEnvelope<Order, ApprovedOrder>(order =>
        order.Lines.Any()
            ? new ApprovedOrder(order, approver)
            : throw new EmptyOrder(order.Id));
```

Carrying on past a failure is a decision, so it takes a decorator and shows up
in the chain:

```csharp
public sealed class Ignored<T>(ILogger log, IEffect<T> origin)
    : EffectEnvelope<T>(async value =>
    {
        try { await origin.Act(value); }
        catch (Exception ex) { log.LogWarning(ex, "optional effect failed"); }
    });

.Effect(new Ignored<ApprovedOrder>(log, new InOrderIndex(index)))   // indexing may fail
```

The chain now states that this step is allowed to fail.

---

## 6. Cookbook

### 6.1 Cancel a subscription — a union carries the two outcomes

```csharp
var outcome = await new FromJson<CancelSubscription>(body)
    .Craft(new SubscriptionFromRepo(subscriptions))
    .Craft(new CancellationOutcome(clock))          // OneOf<Immediate, AtPeriodEnd>
    .Effect(new Cases<Immediate, AtPeriodEnd>(
        immediate => new RevokedAccess(access).Effect(new RefundedRemainder(billing)),
        later     => new ScheduledCancellation(scheduler)
    ))
    .Trigger(new CancellationConfirmation(mail))
    .Yield();
```

```csharp
public sealed class CancellationOutcome(TimeProvider clock)
    : CraftEnvelope<Subscription, OneOf<Immediate, AtPeriodEnd>>(s =>
        s.StartedAt > clock.GetUtcNow().AddDays(-14)
            ? new Immediate(s)
            : new AtPeriodEnd(s, s.CurrentPeriodEnd));
```

Worth noting: `new RevokedAccess(access).Effect(new RefundedRemainder(billing))`
is an `IEffect<Immediate>`. Effects compose with each other, as well as hanging
off a chain.

### 6.2 Import meter readings — a flow and the way back to one value

```csharp
var summary = await new ReadingsFromCsv(upload)   // ISeed<IEnumerable<MeterReading>>
    .Spread()                                     // IFlow<MeterReading>
    .Craft(new WithMeter(meters))
    .Craft(new WithConsumption(previous))
    .Effect(new Plausible(limits))
    .Effect(new InReadingStore(readings))
    .Trigger(new Published<ReadingAccepted>(bus, accepted))
    .Drained()                                    // ISeed<IEnumerable<Consumption>>
    .Craft(new AsImportSummary())
    .Yield();
```

Everything after `Spread()` runs once per reading. `Drained()` brings the flow
back to one value and `AsImportSummary` turns it into the use case's result.

To let an implausible reading pass while the import continues, the tolerance
goes into the chain:

```csharp
.Effect(new Ignored<MeterReading>(log, new Plausible(limits)))
```

### 6.3 Approve a document — three ways in, one chain

```csharp
var document = await new SeedSwitch<Document>(
        (() => actor.IsAuthor(documentId), new DraftFromRepo(documentId, drafts)),
        (() => actor.IsReviewer,           new SubmittedFromRepo(documentId, submissions)),
        (() => actor.IsArchivist,          new VersionFromArchive(documentId, archive))
    )
    .Craft(new WithReviewHistory(reviews))
    .Effect(new AccessLogged(actor, audit))
    .Yield();
```

Three access paths, selected by fact. When every fact passes, `SeedSwitch`
throws, so the use case ends in an exception the edge can translate.

### 6.4 Process an event stream — the same use case behind a bus

```csharp
var flow = bus.Observe<TicketEvent>("tickets").AsFlow()
    .Craft(new WithTicket(tickets))
    .Craft(new WithSla(slas))                    // OneOf<WithinSla, Breached>
    .Effect(new Cases<WithinSla, Breached>(
        ok       => new InTicketStore(tickets),
        breached => new InTicketStore(tickets).Trigger(new EscalationNotification(pager))
    ))
    .Trigger(new Published<TicketProcessed>(outbound, processed));

await foreach (var processed in flow.Yield(ct)) { }
```

The subscription is released when the observable completes, when the token is
cancelled, or when the consumer stops enumerating.

---

## 7. Signals and the shapes that answer them

| Signal | What it tells you | The shape that answers it |
|---|---|---|
| `if` inside a step that picks the return value | a branch lives inside an object | `SeedSwitch`, a union with `Cases`, or cardinality |
| `if` around the chain that picks the next step | the chain's shape comes from the language | a branch step, which takes both paths |
| `if` asking whether anything was found | a count is read as a question | `AtLeast`, which takes the bound and both reactions |
| `bool` as a parameter or return value | two objects share one class | two steps, or an exception |
| `null` as a return value | the type stays silent about absence | `IOptional<T>` or an exception |
| more than four constructor arguments | a chain wears a class | decompose into steps |
| a name ending in `-er`, `-or`, `Service`, `Manager`, `Helper` | the name describes an activity | name the resulting state |
| a `Craft` that writes | the query also commands | `Effect`, or return a new type |
| an `Effect` that changes the value | the signature and the body disagree | `Craft` |
| one class implementing two primitives | two roles in one place | two classes plus `Unchanged` / `CraftAsEffect` |
| `JsonSerializer`, `HttpRequest` or SQL inside a step | the use case reaches outward | a port and an adapter |
| a property on a step | the insides are readable from outside | lift the value into the flow |
| a mutable field in a step | a procedure remains | move the state outward |
| `try`/`catch` inside a step that continues | tolerance is invisible | `Ignored<T>` / `Retried<T>` in the chain |
| a lambda in the chain carrying domain meaning | a class is missing | give it a name |
| a four-field tuple in the flow | a type is missing | a record |

---

## 8. Tests

A step has one method, so a test needs one double, and a double is a class that
returns a value.

```csharp
[Fact]
public async Task ReservedStock_ReservesEveryLine()
{
    var ledger = new FakeLedger();
    await new ReservedStock(ledger).Act(AnOrder.WithLines(2));
    Assert.Equal(2, ledger.Reserved.Count);
}

[Fact]
public async Task WithinCreditLimit_ThrowsWhenExceeded()
    => await Assert.ThrowsAsync<CreditLimitExceeded>(() =>
        new WithinCreditLimit(new FixedCredit(10)).Act(AnOrder.WithTotal(20)));

[Fact]
public async Task AsApproved_CarriesTheApprover()
    => Assert.Equal(approver, (await new AsApproved(approver).Yield(AnOrder.Any())).By);
```

A double is a step like any other:

```csharp
ICraft<ApproveOrder, Order> stubbedLoad = new AsCraft<ApproveOrder, Order>(_ => AnOrder.Any());
```

The chain itself gets one test: that the order holds. Effects writing into a
list are enough for it.

```csharp
[Fact]
public async Task Approval_ReservesBeforeStoring()
{
    var seen = new List<string>();
    await AnOrder.Any().AsSeed()
        .Effect(_ => seen.Add("reserve"))
        .Effect(_ => seen.Add("store"))
        .Yield();
    Assert.Equal(["reserve", "store"], seen);
}
```

---

## 9. Checklist

Per step:

- [ ] The name is a noun phrase for a result or a state.
- [ ] The class is `sealed` and inherits at most from one `…Envelope`.
- [ ] It implements exactly one primitive.
- [ ] It takes up to four constructor arguments, all interfaces or values.
- [ ] Its fields are its constructor parameters, and they stay as given.
- [ ] Absence appears as `IOptional<T>` or as an exception.
- [ ] Decisions appear as cardinality, a union, a branch step, a count gate or a `SeedSwitch`.
- [ ] Case distinctions over types go through `Cases`.
- [ ] Imports cover the domain and the step's own ports.
- [ ] The constructor assigns and the behaviour method computes.
- [ ] A `Craft` delivers a value; an `Effect` and a `Trigger` deliver a `Task`.

Per chain:

- [ ] It reads top to bottom as the description of the use case.
- [ ] Every line sits at the same level of abstraction.
- [ ] It holds steps, and the single `Yield()` at the end runs them.
- [ ] Each layer crossing is a named `Craft`.
- [ ] Each change of cardinality is a named step (`Spread`, `Drained`,
      `FirstOf`, `LastOf`).
- [ ] Tolerance for failure appears as a decorator in the chain.

---

## 10. Limits

What the model leaves to you:

- **A reversible section compensates; it is not atomic.** `AsReversible` takes a
  section's effects back in reverse when a step in it fails, but the writes are real
  while it runs and a reversal can fail. It also cannot wrap a fan-out: `Spread` and
  `Drained` do not exist inside a section.
- **Error decorators are yours to write.** `Retried<T>` and `Ignored<T>` above
  are application code; Tonga's `RetryOnError` applies to `IScalar`.
- **`Cases` is an effect.** To continue a flow differently per case, write two
  chains and select between them with `SeedSwitch`.
- **Synchronization is the caller's.** Steps are immutable, and parallelism is
  arranged outside the chain.
- **Everything is `Task`-based.** A synchronous domain pays for state machines
  beyond its needs.
- **A three-line use case stays a method.** Four objects to store one row read
  worse than one method. The gain arrives once reading a use case means
  separating what belongs together from what is incidental.
