[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)

# Eluvion

Use cases as objects, for .NET.

A use case in Eluvion is a chain of small objects, the steps, each named for what it yields. The chain reads from top to bottom, in the order its steps run.

[Eluvion 0.2.0](https://www.nuget.org/packages/Eluvion/0.2.0) is on NuGet:

```bash
dotnet add package Eluvion
```

It has the four kinds of step: seeds, crafts, effects and triggers. Refusals, reversal and the pictures on this page come with the next release.

This page follows one order through a small shop, [examples/Orders](https://github.com/Meerownymous/Eluvion/tree/main/examples/Orders). The order is read, placed, refused, taken back and tested.

## A seed and a craft read an order

As a customer, I want to see my order again.

As a developer, I want to name and test each step of the read alone.

![The id as the seed, SavedOrder as the ring around it](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-read.svg)

The seed in the middle is where the chain starts, here the id of the order. The craft `SavedOrder` lies around it as a ring and turns the id into the order.

The shop keeps its orders behind an interface of its own:

```csharp
public interface IOrders
{
    /// <summary>
    /// The order saved under the given id, or NoSuchOrder where none
    /// is.
    /// </summary>
    Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId);

    /// <summary>Saves the given order under its id.</summary>
    Task Save(Order order);

    /// <summary>
    /// Removes the order under the given id, where one is saved.
    /// </summary>
    Task Remove(Guid orderId);
}
```

`OneOf<Order, NoSuchOrder>` comes from the OneOf package and holds one of the two. So a missing order is a value that travels the chain like any other.

The use case hands its chain to `SeedEnvelope`, and so it is a seed itself:

```csharp
/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(Guid orderId, IOrders orders)
    : SeedEnvelope<OneOf<Order, NoSuchOrder>>(
        orderId.AsSeed()
            .Craft(
                new SavedOrder(orders)
            )
    );
```

`AsSeed()` makes the id a seed, and the craft asks the orders for it:

```csharp
/// <summary>The order saved under the id, or NoSuchOrder.</summary>
public sealed class SavedOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        orderId => orders.Order(orderId)
    );
```

Nothing runs while we build the chain. The work starts at `Yield()`, which gives the outcome.

## An effect writes the order

As a customer, I want to place an order.

As a developer, I want each write as a step of its own, so the next use case reuses it.

![WishedOrder as the seed, ReservedGoods and InOrders as rings around it](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-write.svg)

An effect acts on the world and passes the order on unchanged. `ReservedGoods` holds the goods on the shelf, and `InOrders` saves the order.

The seed here is the order that the wish of the customer asks for:

```csharp
/// <summary>
/// The order the wish asks for, under a new id for every yield.
/// </summary>
public sealed class WishedOrder(OrderPlacement.Wish wish)
    : SeedEnvelope<Order>(() =>
        Task.FromResult(
            new Order(Guid.NewGuid(), wish.Product, wish.Count)
        )
    );
```

Each effect wraps one call on the interface it writes to:

```csharp
/// <summary>The goods of the order reserved.</summary>
public sealed class ReservedGoods(IStock stock)
    : EffectEnvelope<Order>(
        order => stock.Reserve(order)
    );
```

```csharp
/// <summary>The order saved.</summary>
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(
        order => orders.Save(order)
    );
```

Every step is named for its result. `InOrders` is the order once it stands in the orders, and the next use case that saves an order reuses it.

## A refusal is an outcome

As a customer, I want to hear why the shop turns my order down.

As a developer, I want each refusal as an object, and no `if` in the chain.

![The order passes EmptyOrder and ShortStock, or ends in their outcome](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-refuse.svg)

The order passes two refusals before anything is written. Where one of them holds, the use case ends with its outcome, and the rings beyond it stay still.

```csharp
public sealed class OrderPlacement(
    OrderPlacement.Wish wish,
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failures
) : SeedEnvelope<OneOf<Placed, Unacceptable, OutOfStock>>(
    new WishedOrder(wish)
        .VerifiedAgainst(
            new EmptyOrder(),
            new ShortStock(stock)
        ).Craft(
            new BookedOrder(orders, stock, failures)
        ).Craft(
            new AsPlaced()
        )
)
{
    /// <summary>A wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
```

`.VerifiedAgainst(…)` opens a section: the steps after it run only where no refusal answers. The outcome is the placed order or one of the two refusals. A refusal is a case, an outcome where its condition holds and nothing where it does not. `ShortStock` asks the stock:

```csharp
/// <summary>
/// OutOfStock, where the shelf holds fewer pieces than the order asks.
/// </summary>
public sealed class ShortStock(IStock stock)
    : CaseEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        async order =>
            await stock.Available(order.Product) < order.Count,
        order => new OutOfStock(order.Product)
    );
```

We want a reader to see every way a use case ends in its type. [Control Flow](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#control-flow) in the design guide shows the other steps that decide without an `if`.

## A reversal takes the writes back

As a customer, I want no goods held for an order the shop failed to save.

As a developer, I want each write paired with the step that takes it back.

![The run goes out to InOrders, breaks there and comes back through WithdrawnOrder and ReleasedGoods](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-take-back.svg)

The run reaches `InOrders`, and the save throws. It then comes back through `WithdrawnOrder` and `ReleasedGoods`, the reversals, from the break inwards.

```csharp
public sealed class BookedOrder(
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failures
) : CraftEnvelope<Order, Order>(
    new AsReversible<Order>(failures)
        .Effect(
            new ReservedGoods(stock),
            new ReleasedGoods(stock)
        ).Effect(
            new InOrders(orders),
            new WithdrawnOrder(orders)
        ).Settled()
);
```

`AsReversible` opens a reversible section, and `.Effect(effect, reversal)` pairs a write with its reversal. After the reversals, the exception goes on outwards with its type intact. A reversal that throws goes to `failures`, and the way back goes on.

[ADR 0001](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0001-reversible-sections-instead-of-transactions.md) says why we call this a reversible section and avoid the word transaction.

## A test pictures every outcome

As a maintainer, I want to see at a glance that each outcome has a test.

As a developer, I want the pictures drawn from the tests I write anyway.

![The outcomes of OrderById and OrderPlacement, each with the test that reaches it](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-test.svg)

Each outcome of the two use cases has a test, and the run that throws stands beside them. The picture shows at a glance which outcome lacks a test.

```csharp
[Fact]
public async Task RefusesMoreThanTheShelfHolds()
{
    using var picture =
        new Pictured("Refuses more than the shelf holds");
    Assert.Equal<OneOf<Placed, Unacceptable, OutOfStock>>(
        new OutOfStock("Tea"),
        await new OrderPlacement(
            new("Tea", 6),
            new RamOrders(),
            new RamStock("Tea", 5),
            new AsEffect<ReversalFailure<Order>>(_ => { })
        ).Yield()
    );
}
```

`Pictured` gives a name to the run of the use case that follows it in the test. The rest of the test stays as it was. In this repository, `eluvion-pictures` runs the tests and draws what they reached:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app examples/Orders \
    --tests examples/Orders.Tests \
    --out pictures
```

The tool writes three pages for each use case into `pictures`: its shapes, its depth and its flow. An `index.html` lists the use cases and marks each outcome a test reaches.

## Eluvion with Apia

[Apia](https://github.com/Meerownymous/Apia) is a storage library for .NET by the same author. `examples/Timelines` and `examples/SocialNetwork` write their use cases over its memory. Each run stages its writes and commits them once, and a commit that another run beat answers as an outcome. [examples/README.md](https://github.com/Meerownymous/Eluvion/blob/main/examples/README.md) walks through both.

---

## Four kinds of step make every chain

| | Shape | What it is |
|---|---|---|
| **Seed** | `() → T` | Where the chain starts |
| **Craft** | `T → T'` | Turns the value into another one, and holds the logic |
| **Effect** | `T → T` | Acts on the world and passes the value on |
| **Trigger** | `() → ()` | Fires without regard to the value |

An object is named after its result: `SavedOrder` is the order once read, and `InOrders` is the state after the save. A class named for an activity, such as `StoreOrder`, has no place in a chain.

## A count makes a decision

A chain carries objects alone, so a value in it is never a `bool` and never `null`. A decision is a difference in how many values there are, and the type says how many.

| Type | Values |
|---|---|
| `ISeed<T>` | exactly one |
| `IFlow<T>` | 0..n, and the chain runs once per value |
| `IOptional<T>` | 0..1 |

A named step crosses between them: `Spread`, `Drained`, `FirstOf` and `LastOf`. [Cardinality = Logic](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#cardinality--logic) in the design guide shows them with branches, switches and the gate `AtLeast`. Inside the method of one step, an `if` or a `bool` is ordinary C#.

## A short use case needs no chain

We do not want four objects for a use case that stores one row in three lines, where one method is shorter. The gain starts when a use case mixes what belongs together with what is incidental.

| Before we adopt it | What it means |
|---|---|
| Everything is `Task`-based | A synchronous domain pays for state machines it does not use |
| A reversible section compensates | The writes are real while it runs, and a reversal can fail |
| A reversible section holds no fan-out | `Spread` and `Drained` stand outside it |
| The code targets `net10.0` and is 0.x | Names may change before 1.0 |

## The guides go deeper

- [DESIGN_GUIDE.md](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md): the rules a step follows, with flows, branches and a watched run
- [USECASE_DESIGN.md](https://github.com/Meerownymous/Eluvion/blob/main/USECASE_DESIGN.md): the long form, how to split a use case, with each rule traced to its source
- [GLOSSARY.md](https://github.com/Meerownymous/Eluvion/blob/main/GLOSSARY.md): the words this project uses, and the ones it avoids
- [docs/adr](https://github.com/Meerownymous/Eluvion/tree/main/docs/adr): the decisions, each with its reason

## License

MIT. See [LICENSE](https://github.com/Meerownymous/Eluvion/blob/main/LICENSE).
