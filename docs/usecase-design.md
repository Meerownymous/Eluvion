# Designing a use case

This page designs the use cases of the small shop in [examples/Orders](../examples/Orders), one decision at a time. The [README](../README.md) shows the finished code, and this page gives the reasons behind it.

Every C# block below is in `examples/Orders` or its tests. A test there fails where a block of this page differs from the code.

## A use case starts as one sentence

As a customer, I want to place an order.

As a developer, I want the use case in one sentence before I write a step.

We write down what the shop does with a wish, in the order it happens:

> A customer wishes for some pieces of one product. The shop refuses an empty order and one the stock cannot serve. Otherwise it reserves the pieces, saves the order and answers that it is placed.

The verbs of the sentence are the candidates for steps: wish, refuse, reserve, save and answer. Each one becomes an object of its own, named for what it gives.

## What comes out picks the step

As a developer, I want to know which kind of step each verb is.

We ask of each verb what comes out of it:

| Verb | What comes out | Step | In Orders |
| --- | --- | --- | --- |
| wish | an order under a new id | craft, on the wish as the seed | `WishAsOrder` |
| refuse an empty order | `Unacceptable`, or nothing | craft, a case | `EmptyOrder` |
| refuse a short stock | `OutOfStock`, or nothing | craft, a case | `ShortStock` |
| reserve | the same order, the stock changed | effect | `ReservedPieces` |
| save | the same order, the orders changed | effect | `InOrders` |
| answer | the outcome `Placed` | craft | `OrderAsPlaced` |

Both writes give back the order they took, so they are effects. The shop fires nothing without regard to the value, so it has no trigger.

The values then line up as a chain of types:

```text
Wish     the wish of the customer, the seed
→ Order  WishAsOrder: the order the wish asks for
→ Order  EmptyOrder, ShortStock: the order no refusal answers
→ Order  ReservedPieces: its pieces reserved
→ Order  InOrders: saved
→ OneOf<Placed, Unacceptable, OutOfStock>  OrderAsPlaced, or a refusal
```

[A step is one of five kinds](design-rules.md#a-step-is-one-of-five-kinds) lists every kind with its shape.

## A step is named for what it yields

As a developer, I want to read a chain as what it makes.

Each step below has the name of what it yields, for [a step is named for its result](design-rules.md#a-step-is-named-for-its-result):

| Step | What it yields | The name it avoids |
| --- | --- | --- |
| `FoundOrder` | the order found under the id | `LoadOrder`, `OrderLoader` |
| `InOrders` | the order once it is in the orders | `SaveOrder`, `OrderSaver` |
| `ReservedPieces` | the pieces of the order, reserved | `ReserveStock`, `StockReserver` |
| `OrderAsPlaced` | the order as the outcome `Placed` | `AsPlaced`, `MarkPlaced`, `PlacedMapper` |

A craft that turns one value into another is named `XAsY`. A leading `As` names a wrapper that makes a function or a value into an interface, as `AsCraft`, so `AsPlaced` would mislead:

```csharp
/// <summary>The order as the outcome Placed.</summary>
public sealed class OrderAsPlaced()
    : CraftEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        order => new Placed(order.OrderId)
    );
```

A use case is named for its wish: `OrderPlacement` places an order, and `OrderById` finds one by its id.

## A read answers with a value or its absence

As a customer, I want to see my order again.

As a developer, I want a missing order as a value in the chain.

The shop also finds an order by its id. An id may name no order, and the interface of the orders says so in its type:

```csharp
/// <summary>
/// The order saved under the given id, or NoSuchOrder where none
/// is.
/// </summary>
Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId);
```

`NoSuchOrder` is a record of its own and holds the id that found nothing:

```csharp
public sealed record NoSuchOrder(Guid OrderId);
```

The craft gives back the answer of the orders as it came:

```csharp
/// <summary>The order found under the id, or NoSuchOrder.</summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        orderId => orders.Order(orderId)
    );
```

The use case starts at the id it is wished for and ends with one of the two:

```csharp
/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<Guid, OneOf<Order, NoSuchOrder>>(seed =>
        seed
            .Craft(new FoundOrder(orders))
    );
```

The code holds no null, so the caller answers both cases with `Match`. A caller that forgets `NoSuchOrder` fails to compile.

## A refusal ends the run before a write

As a customer, I want to hear why the shop turns my order down.

As a developer, I want each refusal as an object, asked before anything is written.

We first state what holds for an empty order. A fact is asked of a value and names itself:

```csharp
/// <summary>The fact that an order is empty, of no piece.</summary>
public sealed class IsEmpty()
    : FactEnvelope<Order>(order => order.Count < 1, nameof(IsEmpty));
```

A case pairs the fact with the outcome it gives where the fact holds. Where it does not hold, the case gives nothing, and the order passes on:

```csharp
public sealed class EmptyOrder()
    : CraftEnvelope<
        Order,
        IOptional<OneOf<Placed, Unacceptable, OutOfStock>>
    >(
        new ConditionalCraft<
            Order,
            OneOf<Placed, Unacceptable, OutOfStock>
        >(
            new IsEmpty(),
            new Unacceptable("An order holds one piece at least.")
        )
    );
```

A case that asks the world takes a function in place of the fact:

```csharp
public sealed class ShortStock(IStock stock)
    : CraftEnvelope<
        Order,
        IOptional<OneOf<Placed, Unacceptable, OutOfStock>>
    >(
        new ConditionalCraft<
            Order,
            OneOf<Placed, Unacceptable, OutOfStock>
        >(
            async order =>
                await stock.Available(order.Product) < order.Count,
            order => new OutOfStock(order.Product)
        )
    );
```

An effect that throws would refuse the order as well, and only a caller with a `catch` would learn of the refusal. A case puts `Unacceptable` and `OutOfStock` into the outcome, so the compiler asks every caller to answer them. We keep exceptions for what the shop does not expect, such as a store that is down.

[A refusal is a case](design-rules.md#a-refusal-is-a-case) shows the other steps that answer with an outcome.

## Each write brings its way back

As a customer, I want no pieces reserved for an order the shop failed to save.

As a developer, I want each write paired with the step that takes it back.

Placing an order writes twice: it reserves the pieces, then saves the order. We do not want the pieces to stay reserved where the save fails. So each write gets a reversal, an effect that takes it back:

```csharp
/// <summary>The pieces of the order released in the stock.</summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Release(order.OrderId));
```

```csharp
/// <summary>The order removed from the orders.</summary>
public sealed class RemovedOrder(IOrders orders)
    : EffectEnvelope<Order>(order => orders.Remove(order.OrderId));
```

A reversible section pairs each write with its reversal. It opens on the verified section with `.Reversible(failureBucket)` and closes with `.Settled()`, each call on a line of its own in the chain:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

Where a write throws, the reversals run from that write back to the start, before the exception goes on with its type intact. A reversal that throws goes to the failure bucket, an effect the caller hands in, without stopping the way back.

The writes are real while the section runs. [ADR 0001](adr/0001-reversible-sections-instead-of-transactions.md) says why Eluvion takes them back and has no transaction.

## A use case holds one chain

As a developer, I want the whole use case in one class, readable from top to bottom.

The use case holds one chain, in a class whose constructor takes only what the use case needs. Its `UseCaseEnvelope` hands the chain the seed of the wish:

```csharp
public sealed class OrderPlacement(
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failureBucket
) : UseCaseEnvelope<
    OrderPlacement.Wish,
    OneOf<Placed, Unacceptable, OutOfStock>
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
    /// <summary>A wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
```

The chain reads as the sentence we started from, one call under the other. The steps after `.VerifiedAgainst(…)` run where none of its refusals, asked in order, answers. The writes between `.Reversible(…)` and `.Settled()` are taken back where one of them throws.

The outcome type lists each refusal beside `Placed`, so that a reader sees every way the placement ends from its signature alone.

A test builds the use case as any caller does and hands `Yield(…)` the wish, as `new("Tea", 2)`, with `.Pictured(…)` added to draw the run:

```csharp
await new OrderPlacement(new RamOrders(), stock, new IgnoredFailures())
    .Pictured("Reserves the pieces of the order")
    .Yield(new("Tea", 2));
```

A controller or a consumer does the same without the picture, with the orders and the stock of the app.

## A test for each outcome

As a developer, I want a test for every way a use case ends.

Each case of an outcome type gets a test, and so does a run that throws:

| Outcome | Its tests |
| --- | --- |
| `Order` | `FindsTheSavedOrder` |
| `NoSuchOrder` | `AnswersNoSuchOrderForAnUnknownId` |
| `Placed` | `SavesThePlacedOrder`, `ReservesThePiecesOfTheOrder` |
| `Unacceptable` | `RefusesAnOrderOfNoPiece`, `WritesNothingWhenUnacceptable` |
| `OutOfStock` | `RefusesMorePiecesThanTheStockHas`, `WritesNothingWhenOutOfStock` |
| an `IOException` | `ReleasesThePiecesWhereSavingFails`, `HandsAFailedRemovalToTheFailures` |

`.Pictured(…)` records the run of the use case and names its picture:

```csharp
[Fact]
public async Task AnswersNoSuchOrderForAnUnknownId()
{
    var orderId = Guid.NewGuid();
    Assert.Equal<OneOf<Order, NoSuchOrder>>(
        new NoSuchOrder(orderId),
        await new OrderById(new RamOrders())
            .Pictured("Answers NoSuchOrder for an unknown id")
            .Yield(orderId)
    );
}
```

`.Pictured(…)` builds on `Extended(…)`, which hands each step of the chain through an `IExtending`. A test that reads the passages itself hands the use case `RecordedSteps`, which record into a list:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Extended(
    new RecordedSteps(new ListRecording(passages))
).Yield(new("Tea", 2));
```

A refusal also promises that nothing was written. `UnreachableOrders` and `ReadOnlyStock` fail at every write, so a run without an exception proves it:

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

Its `index.html` marks each outcome a test reaches, so an outcome without a test shows at a glance.

## Where to go next

- [docs/design-rules.md](design-rules.md): the rules every step follows, with flows, branches and counts
- [examples/README.md](../examples/README.md): use cases over the storage library Apia, where a commit that another run beat answers as an outcome
- [docs/adr](adr): the decisions, each with its reason
