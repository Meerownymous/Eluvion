# Designing a use case

On this page, we design the use cases of the small shop in [examples/Orders](../examples/Orders), one decision at a time. The [README](../README.md) shows the finished code, and here you learn the reasons behind it.

Every C# block below is in `examples/Orders` or its tests. A test there fails if a block on this page differs from the code.

## A use case starts as one sentence

As a customer, I want to place an order.

As a developer, I want the use case in one sentence before I write a step.

We write down what the shop does with a wish, in the order it happens:

> A customer wishes for some pieces of one product. The shop refuses the order if it is empty or if there isn't enough in stock. Otherwise it reserves the pieces, saves the order and answers that it is placed.

The verbs in this text are the candidates for steps: wish, refuse, reserve, save and answer. Each one becomes its own object, named for what it gives.

## What comes out picks the step

As a developer, I want to know which kind of step each verb is.

For each verb, we ask what comes out of it:

| Verb | What comes out | Step | In Orders |
| --- | --- | --- | --- |
| wish | an order with a new id | craft, with the wish as the seed | `WishAsOrder` |
| refuse an empty order | `Unacceptable`, or nothing | craft, a case | `EmptyOrder` |
| refuse a short stock | `OutOfStock`, or nothing | craft, a case | `ShortStock` |
| reserve | the same order, and the stock has changed | effect | `ReservedPieces` |
| save | the same order, and the orders have changed | effect | `InOrders` |
| answer | the outcome `Placed` | craft | `OrderAsPlaced` |

Both writes give back the order they took, so they are effects. In this shop, nothing fires without looking at the value, so there is no trigger.

We can now write the values down as a chain of types:

```text
Wish     the wish of the customer, the seed
→ Order  WishAsOrder: the order the wish asks for
→ Order  EmptyOrder, ShortStock: the order no refusal answers
→ Order  ReservedPieces: its pieces reserved
→ Order  InOrders: saved
→ Placed, Unacceptable or OutOfStock  OrderAsPlaced, or a refusal
```

[A step is one of five kinds](design-rules.md#a-step-is-one-of-five-kinds) lists every kind with its shape.

## A step is named for what it yields

As a developer, I want to see in a chain what each step makes.

Each step below is named for what it yields, because [a step is named for its result](design-rules.md#a-step-is-named-for-its-result):

| Step | What it yields | The name it avoids |
| --- | --- | --- |
| `FoundOrder` | the pieces of the order with the given id | `LoadOrder`, `OrderLoader` |
| `InOrders` | the order after it was added to the orders | `SaveOrder`, `OrderSaver` |
| `ReservedPieces` | the pieces of the order, reserved | `ReserveStock`, `StockReserver` |
| `OrderAsPlaced` | the order as the outcome `Placed` | `AsPlaced`, `MarkPlaced`, `PlacedMapper` |

A craft that turns one value into another is named `XAsY`. A name that starts with `As` is for a wrapper that turns a function or a value into an interface, such as `AsCraft`. So `AsPlaced` would be misleading:

```csharp
/// <summary>Placed, as the outcome of the order.</summary>
public sealed class OrderAsPlaced()
    : CraftEnvelope<
        Order,
        OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
    >(order => new OrderPlacement.Placed(order.OrderId));
```

A use case is named for its wish: `OrderPlacement` places an order, and `OrderById` finds one by its id.

## A read answers with a value or its absence

As a customer, I want to see my order again.

As a developer, I want a missing order to be a value in the chain.

The shop can also find an order by its id. There may be no order with that id, and the return type in the interface says so:

```csharp
/// <summary>
/// Order with this id, or NoSuchOrder if there is none.
/// </summary>
Task<OneOf<Order, NoSuchOrder>> Order(
    Guid orderId, CancellationToken cancel = default
);
```

`NoSuchOrder` is a separate record with the id that wasn't found:

```csharp
public sealed record NoSuchOrder(Guid OrderId);
```

The craft packs the order into a record that the use case declares for its caller. A missing order goes through unchanged:

```csharp
/// <summary>
/// Pieces of the order that the wish names, or NoSuchOrder.
/// </summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<
        OrderById.Wish,
        OneOf<OrderById.OrderedPieces, NoSuchOrder>
    >(async (wish, cancel) =>
        (
            await orders.Order(wish.OrderId, cancel)
        ).Match<OneOf<OrderById.OrderedPieces, NoSuchOrder>>(
            order =>
                new OrderById.OrderedPieces(
                    order.Product, order.Count
                ),
            missing => missing
        )
    );
```

The use case starts with the wish and ends with one of the two. [It packs its data anew](design-rules.md#a-use-case-packs-its-data-anew), so the stored `Order` stays inside:

```csharp
/// <summary>Pieces of the order with this id.</summary>
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<
        OrderById.Wish,
        OneOf<OrderById.OrderedPieces, NoSuchOrder>
    >(seed =>
        seed
            .Craft(new FoundOrder(orders))
    )
{
    /// <summary>Wish to see an order again.</summary>
    public sealed record Wish(Guid OrderId);

    /// <summary>Pieces of one product that were ordered.</summary>
    public sealed record OrderedPieces(string Product, int Count);
}
```

There is no null in the code, so the caller handles both cases with `Match`. If you forget `NoSuchOrder`, your code doesn't compile.

## A refusal ends the run before a write

As a customer, I want to hear why the shop turns my order down.

As a developer, I want each refusal to be an object that is asked before anything is written.

First, we write down what makes an order empty. That is a fact. You ask it about a value, and it knows its own name:

```csharp
/// <summary>Whether an order has no pieces.</summary>
public sealed class IsEmpty()
    : FactEnvelope<Order>(order => order.Count < 1, nameof(IsEmpty));
```

A case combines the fact with an outcome. If the fact is true, the case gives that outcome. If it isn't, the case gives nothing, and the order goes on:

```csharp
public sealed class EmptyOrder()
    : CraftEnvelope<
        Order,
        IOptional<
            OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
        >
    >(
        new ConditionalCraft<
            Order,
            OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
        >(
            new IsEmpty(),
            new Unacceptable("An order holds one piece at least.")
        )
    );
```

If a case has to ask the outside world, it takes a function instead of the fact:

```csharp
public sealed class ShortStock(IStock stock)
    : CraftEnvelope<
        Order,
        IOptional<
            OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
        >
    >(
        new ConditionalCraft<
            Order,
            OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
        >(
            async (order, cancel) =>
                await stock.Available(order.Product, cancel)
                    < order.Count,
            order => new OutOfStock(order.Product)
        )
    );
```

An effect that throws would refuse the order as well, but only a caller with a `catch` would find out. A case puts `Unacceptable` and `OutOfStock` into the outcome, so the compiler makes every caller handle them. We keep exceptions for what the shop doesn't expect, such as a store that is down.

[A refusal is a case](design-rules.md#a-refusal-is-a-case) shows the other steps that answer with an outcome.

## Each write brings its way back

As a customer, I don't want pieces to stay reserved for an order that the shop failed to save.

As a developer, I want each write paired with the step that takes it back.

Placing an order writes twice: it reserves the pieces, then it saves the order. If saving fails, the pieces would stay reserved for nobody. So each write gets a reversal, an effect that takes it back:

```csharp
/// <summary>
/// Effect that releases the pieces of the order in the stock.
/// </summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Release(order.OrderId));
```

```csharp
/// <summary>Effect that removes the order.</summary>
public sealed class RemovedOrder(IOrders orders)
    : EffectEnvelope<Order>(order => orders.Remove(order.OrderId));
```

A reversible section pairs each write with its reversal. We open it on the verified section with `.Reversible(failureBucket)` and close it with `.Settled()`. Each call is on its own line in the chain:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

If a write throws, the reversals run from that write back to the start. Then the caller gets the exception. If a reversal throws, its failure goes to the failure bucket, an effect that the caller passes in, and the remaining reversals still run.

The writes are real while the section runs, and [ADR 0001](adr/0001-reversible-sections-instead-of-transactions.md) says why Eluvion takes them back and has no transaction.

## A use case holds one chain

As a developer, I want the whole use case in one class that I can read from top to bottom.

The use case is a class with one chain, and its constructor takes only what the use case needs. Its `UseCaseEnvelope` gives the chain the seed of the wish:

```csharp
public sealed class OrderPlacement(
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failureBucket
) : UseCaseEnvelope<
    OrderPlacement.Wish,
    OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
>(seed =>
    seed
        .Craft(new WishAsOrder())
        .VerifiedAgainst(new EmptyOrder(), new ShortStock(stock))
        .Reversible(failureBucket)
        .Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
        .Effect(new InOrders(orders), new RemovedOrder(orders))
        .Settled()
        .Craft(new OrderAsPlaced())
)
{
    /// <summary>Wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);

    /// <summary>Outcome when the order is placed.</summary>
    public sealed record Placed(Guid OrderId);
}
```

The chain says the same as the text we started with, one call under the other. `.VerifiedAgainst(…)` asks its refusals in order, and the steps after it only run if none of them applies. If a write between `.Reversible(…)` and `.Settled()` throws, the writes are taken back.

The outcome type lists each refusal next to `Placed`, so you only need the signature to see every way the placement can end.

In a test, we build the use case like any other caller, pass the wish `new("Tea", 2)` to `Yield(…)`, and add `.Pictured(…)` to draw the run:

```csharp
await new OrderPlacement(new RamOrders(), stock, new IgnoredFailures())
    .Pictured("Reserves the pieces of the order")
    .Yield(new("Tea", 2));
```

A controller or a consumer does the same without the picture, and uses the orders and the stock of the app.

## A test for each outcome

As a developer, I want a test for every way a use case can end.

We write a test for each case of an outcome type, and also for a run that throws:

| Outcome | Its tests |
| --- | --- |
| `OrderedPieces` | `FindsTheSavedOrder` |
| `NoSuchOrder` | `AnswersNoSuchOrderForAnUnknownId` |
| `Placed` | `SavesThePlacedOrder`, `ReservesThePiecesOfTheOrder` |
| `Unacceptable` | `RefusesAnOrderOfNoPiece`, `WritesNothingWhenUnacceptable` |
| `OutOfStock` | `RefusesMorePiecesThanTheStockHas`, `WritesNothingWhenOutOfStock` |
| an `IOException` | `ReleasesThePiecesWhereSavingFails`, `HandsAFailedRemovalToTheFailures` |

`.Pictured(…)` records the run of the use case and gives its picture a name:

```csharp
[Fact]
public async Task AnswersNoSuchOrderForAnUnknownId()
{
    var orderId = Guid.NewGuid();
    Assert.Equal<OneOf<OrderById.OrderedPieces, NoSuchOrder>>(
        new NoSuchOrder(orderId),
        await new OrderById(new RamOrders())
            .Pictured("Answers NoSuchOrder for an unknown id")
            .Yield(new(orderId))
    );
}
```

`.Pictured(…)` builds on `Extended(…)`, which sends each step of the chain through an `IExtending`. If your test should read the passages itself, pass `RecordedSteps` to the use case. They record into a list:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Extended(
    new RecordedSteps(new ListRecording(passages))
).Yield(new("Tea", 2));
```

After a refusal, nothing may have been written. `UnreachableOrders` and `ReadOnlyStock` fail at every write, so a run without an exception proves it:

```csharp
[Fact]
public async Task WritesNothingWhenOutOfStock() =>
    Assert.Null(
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new UnreachableOrders(),
                new ReadOnlyStock(new TeaStock()),
                new IgnoredFailures()
            ).Pictured("Writes nothing when out of stock")
                .Yield(new("Tea", 6))
        )
    );
```

`eluvion-pictures` runs the tests and draws what they reached:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app examples/Orders \
    --tests examples/Orders.Tests \
    --out pictures
```

Its `index.html` marks each outcome that a test reaches, so you see at a glance which outcome has no test.

## Where to go next

- [docs/design-rules.md](design-rules.md): the rules every step follows, with flows, branches and counts
- [Timelines.Eluvion](https://github.com/Meerownymous/Apia/tree/main/examples/Timelines.Eluvion): use cases with the storage library Apia, which give you an outcome if another run commits first
- [docs/adr](adr): the decisions, each with its reason
