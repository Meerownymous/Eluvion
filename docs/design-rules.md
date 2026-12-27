# Design rules

These rules hold for every use case built on Eluvion, beside the general C# rules of [Strictify](https://github.com/Meerownymous/Strictify/tree/main/docs/rules), each with a page. [usecase-design.md](usecase-design.md) shows them at work on one use case.

| Id | Rule | Section |
| --- | --- | --- |
| ELV1 | No `bool` travels a chain | [A count makes the decision](#a-count-makes-the-decision) |
| ELV2 | No `null` travels a chain | [Null stops at the boundary](#null-stops-at-the-boundary) |
| ELV3 | No logic hides outside the steps | [A count makes the decision](#a-count-makes-the-decision) |
| ELV4 | No `if`, `switch` or `?:` decides the shape of a chain | [A branch is a step](#a-branch-is-a-step) |
| ELV5 | A step transforms, selects, expands, acts or fires | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| ELV6 | A step is named for its result | [A step is named for its result](#a-step-is-named-for-its-result) |
| ELV8 | No class takes the bare name of an interface or a namespace | [A step is named for its result](#a-step-is-named-for-its-result) |
| ELV10 | A step implements an interface of Eluvion before one of its own | [An object is built once](#an-object-is-built-once) |
| ELV13 | Nothing changes after it is built | [An object is built once](#an-object-is-built-once) |
| ELV14 | A smart only wraps | [A smart only wraps](#a-smart-only-wraps) |
| ELV19 | An exception type ends in `Exception` | [A fact is asked](#a-fact-is-asked) |

The missing ids moved to Strictify, as [ADR 0002](adr/0002-the-rules-ship-as-their-own-package.md) records.

A rule about a chain reaches the chain alone. Inside the method of one step, an `if`, a `bool` and a loop are ordinary C#.

## A step is one of five kinds

A use case holds one chain of steps, which one `Yield(…)` runs. A seed starts it with one value, `() → T`. A flow starts it with 0..n values. Every step after the start is one of five kinds (ELV5), picked by what comes out:

| Kind | Interface | Shape | What comes out |
| --- | --- | --- | --- |
| Transform | `ICraft` | `T → T'` | the value, changed in type or content |
| Select | `ICraft` | `T → 0..1 T` | the value where a statement holds, or none |
| Expand | `ICraft` | `T → 0..n T'` | as many values as the step finds |
| Effect | `IEffect` | `T → T` | the same value, after a write to the world outside |
| Trigger | `ITrigger` | `() → ()` | the same value, after an event or a notice fired |

An effect changes a database or a cache, and the value travels on as it came. A trigger fires on its own, and the value waits.

An effect writes, a craft turns, and no step does both. A value a write needs, such as an id, comes from a craft ahead of the write:

```csharp
// A craft that writes and hands back its input hides a write
public sealed class StoredOrder(IOrders orders)
    : CraftEnvelope<Order, Order>(async order =>
    {
        await orders.Save(order);
        return order;
    });

// The same write as an effect
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(order => orders.Save(order));
```

A class implements one kind of step, for [STRICT1002](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1002.md) gives it one interface. Where a step has to take the place of another kind, a bridge of the library does it:

```csharp
// An effect in the place of a craft
ICraft<Order, Order> reserved =
    new Unchanged<Order>(new ReservedPieces(stock));

// A craft in the place of an effect, its result dropped
IEffect<Order> found =
    new CraftAsEffect<Order, Customer>(new OrderCustomer(customers));

// An effect, or a trigger, ahead of a craft, as one craft for a part of
// the library that takes a craft, where a use case chains the two
ICraft<Order, Invoice> invoiced =
    new Effected<Order, Invoice>(
        new InOrders(orders),
        new OrderAsInvoice()
    );
```

## A count makes the decision

A chain carries the answer to a question as a count. A condition that holds gives one value, one that fails gives none, and several matches give several (ELV3).

Expand is where a count comes from. This step gives back one post where the user may delete it, and the chain runs once per post it gets:

```csharp
static IEnumerable<Post> PostsDeletableBy(User user, Post post)
{
    if (post.AuthorId == user.Id || user.IsAdmin)
        yield return post;
}
```

Select narrows a flow to the values that a fact holds for. `Matching` is that step, so the facts that validate a value also select it:

```csharp
seed.Spread().Matching(new IsDeletableBy(user))
```

We use the fact where a chain also validates against it, and the Expand where the step builds what it passes on. Either way, the fact is asked for each value at yield, and no step asks whether anything was found.

The type says how many values there are:

| Type | Values |
| --- | --- |
| `ISeed<T>` | exactly one |
| `IFlow<T>` | 0..n, and the chain runs once per value |
| `IOptional<T>` of Tonga | 0..1 |

A named step crosses between them:

| Step | Crossing |
| --- | --- |
| `Spread` | `ISeed<IEnumerable<T>>` or `ISeed<IAsyncEnumerable<T>>` → `IFlow<T>` |
| `FirstSpawned`, `LastSpawned` | `IFlow<T>` → `ISeed<IOptional<T>>` |
| `Drained` | `IFlow<T>` → `ISeed<IEnumerable<T>>` |

An empty flow is a normal outcome: nothing matched, so nothing runs. Where a use case reacts to it, the reaction is one more step, which breaks the run or yields something else.

`AtLeast` is that step where the reaction depends on how many values there are. It is an effect and takes the bound and both reactions, so no chain carries one alone:

```csharp
.Drained()
.AtLeast(1, onMet: new Stored(repo), onShort: new NothingFound(log))
```

The library leaves it to the caller whether a short flow is an error. A chain never carries a `bool` as its value: no `ISeed<bool>`, no `ICraft<T, bool>` (ELV1).

## A branch is a step

Where a use case branches, the branch is a step of the chain (ELV4). Both paths are its parameters, so the compiler asks for the second one:

```csharp
// The language decides the shape of the chain
if (user.Id == post.AuthorId)
    seed.Effect(new Deleted(repo));
else
    seed.Effect(new Refused(log));

// A step decides it
seed.Branch(
    () => user.Id == post.AuthorId,
    onTrue: new Deleted(repo),
    onFalse: new Refused(log)
)
```

`.Branch(…)` chains on a seed, a craft, a flow, an effect and a trigger. Two effects make an `EffectBranch` and two triggers a `TriggerBranch`, which keep the value, and two crafts of one result type a `CraftBranch`.

The branch asks its condition at every yield, so a chain built on a changing condition follows the change.

A branch has two ways, and more cases take a switch:

| Step | Picks |
| --- | --- |
| `FirstHoldingSeed` | the first origin whose condition holds |
| `CraftSwitch`, `.Switch(…)` | the first case that answers for the value, and its `otherwise` craft where none does |

A case is a Select onto `0..1`, an `AsCase` or a class wearing `CaseEnvelope`. It is named for the situation it answers.

Where two paths yield types of their own, the result is a union, and `Cases` gives each case its own effect. Each effect then takes its concrete type and is tested alone:

```csharp
.Effect(
    new Cases<Approvable, Declined>(
        approvable => new InApprovalQueue(queue),
        declined => new InDeclineLog(log)
    )
)
```

## A refusal is a case

An outcome that we store, forward or answer is a value, and a union holds it. A failure that nobody expects arrives as an exception.

Refusals ahead of the rest of a chain open a section with `.VerifiedAgainst(…)`. The steps stand flat behind it and run only where no refusal answers:

```csharp
seed
    .Craft(new WishAsOrder())
    .VerifiedAgainst(new EmptyOrder(), new ShortStock(stock))
    .Reversible(failureBucket)
    .Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
    .Effect(new InOrders(orders), new RemovedOrder(orders))
    .Settled()
    .Craft(new OrderAsPlaced())
```

A craft case sees the value and may ask the world outside about it, as `ShortStock` asks the stock. A seed case, an `Eluvion.Seed.AsCase` or its `CaseEnvelope`, asks what it was built with.

| Step | What it does |
| --- | --- |
| `.Settled()` | finishes the section; `UseCaseEnvelope` does it itself where it takes one |
| `.Answered(…)` | finishes the section with one answer for each case of a `OneOf` outcome |
| `.CraftOrElse(craft, answer)` | runs a step that may turn out otherwise on its own, such as a write that another run beat, and puts the answer to the value it took into the outcome for its other case |

## A chain meets a failing step

A database or a service fails now and then. The chain names its answer to that failure beside the step, where a `try` around the `Yield()` would hide it:

| The failure | Step | What it does |
| --- | --- | --- |
| passes by itself, such as a lost connection | `.CraftOrRetry(craft, attempts)`, `.EffectOrRetry(effect, attempts)` | runs the step again at once, the first run counted as an attempt, and the last attempt throws on |
| leaves another answer that is good enough | `.CraftOrFallback(craft, fallback)` | goes on with the value of a function, or with another craft of the same input |
| is an answer the caller has to know | `.CraftOrElse(craft, failureAsCase)` | makes a case of the outcome from the exception that the function names, its subclasses included, and lets every other one pass |
| is a fault nobody expects | none of them | the exception ends the run |

```csharp
seed
    .CraftOrRetry(new FoundOrder(orders), attempts: 3)
    .CraftOrFallback(new OrderPrice(shop), new KnownPrice(cache))
    .CraftOrElse(
        new PaidPrice(bank),
        (BankDownException failure) =>
            new BankUnreachable(failure.Message)
    )
```

The exception that a chain names belongs to the domain, for the use case knows no HTTP and no database. The service stands behind an interface of the domain, so `PaidPrice` takes an `IBank`. The implementation over HTTP translates: it catches what its client throws, a timeout included, and throws a `BankDownException`.

| Before we take it | What it means |
| --- | --- |
| a retry of an effect | a write may fail after it reached the store, so a second one has to do no harm |
| a fallback | it swallows the exception, so no caller learns of the failure |
| a retry or a fallback | an `OperationCanceledException` passes through, so an implementation whose client throws its timeout as one translates it first |

A seed and a section have these calls. Elsewhere, such as in a reversible section or on a flow, the decorator takes the step, and one decorator takes another:

```csharp
.Effect(
    new Retrying<Order>(new InOrders(orders), 3),
    new RemovedOrder(orders)
)

.Craft(
    new BackFalling<Order, Price>(
        new Retrying<Order, Price>(new OrderPrice(shop), 3),
        new KnownPrice(cache)
    )
)
```

`FailureAsCase` is the decorator behind `.CraftOrElse(craft, failureAsCase)`. A recorded run keeps each attempt of a step that such a call takes, and a picture draws the last one. A decorator handed in as a step shows as one step.

## A reversible section takes its writes back

`.Reversible(failureBucket)` opens a reversible section on a verified section. `.Effect(effect, reversal)` pairs each write with the step that takes it back. `AsReversible` builds the same section as an object, for a part of the library that takes a craft. A use case writes it in its chain, as [ADR 0005](adr/0005-a-use-case-writes-its-sections-flat.md) records, up to the `.Settled()` that closes it:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

Where a step in it fails, the reversals run backwards from the break, before the exception goes on outwards with its type. A reversal that fails goes to the failure bucket, an `IEffect<ReversalFailure<T>>` that the caller hands in.

`Spread` and `Drained` are missing inside a section, so a fan-out stays outside it. The writes are real while the section runs, and [ADR 0001](adr/0001-reversible-sections-instead-of-transactions.md) says why we avoid the word transaction.

## A fact is asked

A fact is a statement about a value, and the chain asks it at yield. `IFact<T>` answers whether it holds for a value and what a message calls it where it fails.

`Validated<T>` asks its facts in their order and breaks the run at the first that fails. It is an effect, so the value travels on where every fact holds:

```csharp
.Effect(
    new Validated<CreatePost>(
        new AsFact<CreatePost>(
            post => post.Title.Length > 0,
            "title given"
        ),
        new TitleWithinLimit()
    )
)

.Effect(new Validated<int>(n => n > 0, n => n < 100))
```

A fact arrives as a function or as an object, and each has a constructor, so the call needs no cast. A fact of its own passes its class name as its description, and a bare function calls itself `AsFact`:

```csharp
public sealed class TitleWithinLimit()
    : FactEnvelope<CreatePost>(
        post => post.Title.Length <= 120,
        nameof(TitleWithinLimit)
    );
```

The break is an `UnfulfilledFactException`, and its message names the fact. An exception type ends in `Exception` (ELV19).

The same facts select a flow through `Matching`, for both ask one interface. Nothing in the library reads an attribute.

## Null stops at the boundary

No `null` travels a chain (ELV2). Every project turns on nullable reference types, and [STRICT1016](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md), [STRICT1023](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1023.md) and [STRICT1024](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1024.md) keep null, `??` and `!` out of the code.

A third party makes no such promise. `Arrived<T>` takes a value from outside, hands it on where it came, and throws `NullArrivedException` where it is missing:

```csharp
new Arrived<Post>(() => JsonSerializer.Deserialize<Post>(body))
    .Value()
```

Every value from outside goes through it, `FromJson` too, for the serializer answers null for the JSON literal `null`. [Null at the border of a third-party API](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1016.md#null-at-the-border-of-a-third-party-api) shows the one statement for an API that asks for null.

## A step is named for its result

A step is named for the result it yields or the state it leaves (ELV6). The name of an activity says what the step does, and the reader still has to find out what comes out:

| We write | We avoid | Because |
| --- | --- | --- |
| `NeedingEvaluation` | `NeedsEvaluation` | the values that still need it |
| `SanitizedHtml` | `HtmlSanitizer` | the value once cleaned |
| `WithinCreditLimit` | `OrderValidator` | the state it makes sure of |
| `ReservedStock` | `ReserveStock` | the state it leaves |
| `InOrderRepo` | `SaveOrder` | where the value lives afterwards |
| `OrderFromRepo` | `OrderRepositoryHelper` | where the value comes from |
| `WarehouseNotification` | `NotifyWarehouse` | the thing that fires |

A leading `As` names a wrapper that makes a function or a value into an interface, as `AsCraft`. Every other step follows these patterns:

| Pattern | Means |
| --- | --- |
| `WithX` | the value enriched by X |
| `XAsY` | X turned into Y |
| `InX` | the value once an effect put it into X |
| `XFromY` | X, taken from Y |
| `Xing` or a plural | the resulting set |
| `XNotification` | a trigger |
| `Retrying`, `BackFalling` | a decorator: the step it takes, with an answer to its failure |

A class of an interface in the table below needs no noun of its interface, which [STRICT4001](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4001.md) asks of others: `CountLabel` is an `ILabel`.

| Interface | A class is named for | Example |
| --- | --- | --- |
| `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow` | its result, in the patterns above | `InRepo` |
| `IFact` | what holds | `IsPayable` |
| `IUseCase` | what happens | `OrderPlacement` |
| `IExtending` | the steps it gives back | `RecordedSteps` |
| `IText`, `IScalar`, `IMap` of Tonga | what sets it apart, as Tonga's own `Trimmed` | `Arrived`, an `IScalar` |

A project that builds objects of Tonga adds `IText, IScalar, IMap` to the line that [the build holds three rules](#the-build-holds-three-rules) shows.

A class never takes the bare name of an interface or a namespace (ELV8): `Reversible : IReversible` is out, as is `Recording : IExtending` beside `IRecording`.

A family of steps keeps its word across several interfaces:

| Family | Members |
| --- | --- |
| Link | `CraftLink`, `SeedLink` |
| Branch | `CraftBranch`, `EffectBranch` |
| Morph | `CraftMorph`, `TriggerMorph` |
| XSeed, XFlow | `CraftSeed`, `SwitchSeed`, `BranchFlow` |
| XAfterY | `CraftAfterEffect`, `BranchAfterCraft` |
| Crafted… | `CraftedSeed`, `CraftedFlow` |
| AsX | `AsCraft`, `AsSeed` |
| XEnvelope | `CraftEnvelope`, `FactEnvelope` |

A name in -er or -or names an activity, and Eluvion turns it down. [STRICT4007](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4007.md) turns down `Handler`, `Producer` and `Factory` everywhere.

A class of an interface of .NET carries its noun, -er included: the private `ChannelObserver` of `Observed` is an `IObserver<T>`. A function that a step takes is named for what it makes of what, as [STRICT4005](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT4005.md) asks: `valueAsCrafted`.

## An object is built once

[STRICT1003](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1003.md) asks an interface of every class with behaviour. A new step takes one of Eluvion's before one of its own (ELV10): `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IReversible`, `ISection`, `IReversibleSection` or `IFact`.

A reversal is bound to its value and needs no input, so it is an `ITrigger`.

Nothing changes after it is built (ELV13). A step is `sealed`, keeps its constructor parameters as they came and computes in its one method:

```csharp
// A count in the step: the second run sees the first
public sealed class ReservedStock : EffectEnvelope<Order>
{
    private int reserved;
    public ReservedStock(IStockLedger ledger)
        : base(async order => { reserved++; }) { }
}

// The count lives in the metrics, where state belongs
public sealed class ReservedStock(
    IStockLedger ledger,
    IMetrics metrics
) : EffectEnvelope<Order>(async order =>
    {
        await ledger.Reserve(order.Lines);
        metrics.Increment("stock.reserved");
    });
```

The library leaves synchronization to the caller, so a step that concurrent chains share keeps nothing that one run left behind.

A reversible section carries how far it got in the value it hands on, an `IReachedValue<T>`: the value with the way back from it. Its steps share no ledger.

The constructor takes its arguments and hands them on, and the work waits for `Yield`, `Act` or `Fire`. Building a chain then costs allocations alone, also for a chain that never runs:

```csharp
// The constructor waits for a task while the chain is built
public sealed class OrderFromRepo : CraftEnvelope<OrderId, Order>
{
    public OrderFromRepo(IOrders orders, OrderId id)
        : base(_ => orders.Single(id).Result) { }
}

// The lambda runs when Yield runs
public sealed class OrderFromRepo(IOrders orders)
    : CraftEnvelope<OrderId, Order>(id => orders.Single(id));
```

A step takes four constructor arguments at most. Six would make it a chain inside a class, and the use case that holds the chain takes the arguments of all its steps.

## A smart only wraps

A smart is an extension method on an interface of Eluvion. It builds an object and returns it, and runs nothing while the chain is written (ELV14):

```csharp
// Wraps: AsSeed asks the scalar at yield
public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
    new AsSeed<T>(scalar);

// Runs: the value is read while the chain is written
public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
    new AsSeed<T>(scalar.Value());
```

[STRICT1025](https://github.com/Meerownymous/Strictify/blob/main/docs/rules/STRICT1025.md) goes one step further: a smart makes one new object of a class that begins with its name. Most of our classes end in the noun of what they give: `.Craft(…)` on a seed is a `CraftSeed`, `.Branch(…)` on a flow a `BranchFlow`. On a single step the class names the step ahead of it: `.Branch(…)` on a craft is a `BranchAfterCraft`.

A smart of our own puts its step into such a class, which wears the envelope of what it gives. A decision in it is a branch step:

```csharp
public sealed class InvoicedSeed(ISeed<Order> origin)
    : SeedEnvelope<Invoice>(
        origin.Craft(new OrderAsInvoice())
    );

public static ISeed<Invoice> Invoiced(
    this ISeed<Order> origin
) =>
    new InvoicedSeed(origin);
```

`SeedEnvelope`, `SectionEnvelope` and `FlowEnvelope` hand each further step to what they wrap, so a recorded chain records the steps behind the smart too. One made of a function starts anew, and the steps behind it go unrecorded. [ADR 0007](adr/0007-a-smart-makes-an-object-of-its-name.md) says why.

`.Yield(…)` is excepted, for it is the edge where a caller runs the chain: on a use case, and with one answer for each case of a `OneOf` outcome, as [ADR 0002](adr/0002-the-rules-ship-as-their-own-package.md) records.

## A use case holds one chain

A use case reads as one flat chain. Each of its steps stands in that chain, every call on a line of its own at one level, the calls of a section included. Only parts of the library nest, such as envelopes and bridges, never a step of the use case.

A use case holds one chain, from the seed of its wish to its last step, and starts no other. Its class, whose constructor takes only what the use case needs, hands `UseCaseEnvelope<TWish, TOutcome>` a lambda that writes the chain on the seed:

```csharp
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<Guid, OneOf<Order, NoSuchOrder>>(seed =>
        seed
            .Craft(new FoundOrder(orders))
    );
```

A controller, a consumer or a scheduler builds the use case and hands `Yield(…)` the wish. A wish record goes in as `Yield(new("Tea", 2))`, its type unnamed. We keep that edge thin, so it needs no test of its own:

```csharp
app.MapGet("/orders/{id}", async (Guid id) =>
    Results.Ok(
        await new OrderById(orders).Yield(id)
    )
);
```

The same steps serve a request and a queue, for the transport is an `ISeed` or an `IFlow`. A named craft maps what the edge receives to what the use case takes, so the use case knows no HTTP.

## The build holds three rules

[Eluvion.Rules](../src/Eluvion.Rules/README.md) holds ELV1, ELV4 and ELV14 as an analyzer, and its README says what each flags. Installing Eluvion carries none of them, as [ADR 0002](adr/0002-the-rules-ship-as-their-own-package.md) explains.

A project that installs Eluvion.Rules raises the three ids to `error` in its `.editorconfig`, as [Severity is yours](../src/Eluvion.Rules/README.md#severity-is-yours) shows.

A project that builds with Strictify lists the eight interfaces whose classes need no noun, on one line under `[*.cs]`: `strictify.interfaces_without_noun = ISeed, ICraft, IEffect, ITrigger, IFlow, IFact, IUseCase, IExtending`.

## Signals

A review looks for these signals, and each links the section that answers it.

| Signal | Section |
| --- | --- |
| an `if` around the chain that picks the next step | [A branch is a step](#a-branch-is-a-step) |
| an `if` that asks whether anything was found | [A count makes the decision](#a-count-makes-the-decision) |
| a `bool` as the value of a chain | [A count makes the decision](#a-count-makes-the-decision) |
| an effect that throws for an outcome the domain knows | [A refusal is a case](#a-refusal-is-a-case) |
| a `try` around a `Yield(…)` | [A chain meets a failing step](#a-chain-meets-a-failing-step) |
| a `null` as a result | [Null stops at the boundary](#null-stops-at-the-boundary) |
| a name in -er or -or, or the name of an activity | [A step is named for its result](#a-step-is-named-for-its-result) |
| a craft that writes and gives back its input | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| an effect that changes the value | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| one class of two kinds of step | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| a field that a step changes | [An object is built once](#an-object-is-built-once) |
| more than four constructor arguments | [An object is built once](#an-object-is-built-once) |
| a smart that yields, acts or awaits | [A smart only wraps](#a-smart-only-wraps) |
