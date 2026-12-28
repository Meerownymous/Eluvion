[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)

# Eluvion

Use cases as objects, for .NET.

A use case in Eluvion holds one chain of small objects, the steps, each named for what it yields. The chain reads from top to bottom, in the order its steps run.

[Eluvion 0.2.0](https://www.nuget.org/packages/Eluvion/0.2.0) is on NuGet, for net9.0:

```bash
dotnet add package Eluvion
```

That release lacks the refusals, the reversal, the pictures and [the agents template](#a-template-teaches-our-coding-agent-eluvion), which writes an `AGENTS.md` for the coding agents of a project. This page shows the code of this repository, which targets net10.0.

This page follows one order through a small shop, [examples/Orders](https://github.com/Meerownymous/Eluvion/tree/main/examples/Orders). The order is found, placed, refused, taken back and tested.

## A seed and a craft find an order

As a customer, I want to see my order again.

As a developer, I want to name each step that finds the order.

![The id of the order is the seed, and FoundOrder turns it into the order or NoSuchOrder](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-read.svg)

The seed at the top is where the chain starts, here the id of the order. The craft `FoundOrder` stands below it and turns the id into the order.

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

The use case holds the chain, in a class that hands it to `UseCaseEnvelope`. The envelope hands the chain the seed of the wish, here the id:

```csharp
/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<Guid, OneOf<Order, NoSuchOrder>>(seed =>
        seed
            .Craft(new FoundOrder(orders))
    );
```

The constructor takes what the use case needs, here the orders, and the craft asks them for the id:

```csharp
/// <summary>The order found under the id, or NoSuchOrder.</summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        orderId => orders.Order(orderId)
    );
```

We can build a use case anywhere and hand it on, for it reads nothing before `Yield(orderId)` hands it the wish. [The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) give the shape of each kind of step.

## An effect writes the order

As a customer, I want to place an order.

As a developer, I want each write as a step of its own, named for what it leaves behind.

![The order passes ReservedPieces and InOrders and comes out unchanged](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-write.svg)

The order passes `ReservedPieces`, then `InOrders`, and goes on unchanged. In `OrderPlacement` both run once the refusals of the next section let the order pass, before `OrderAsPlaced` makes it `Placed`.

An effect acts on the world, here through one call on an interface, and hands the value on as it came:

```csharp
/// <summary>The pieces of the order reserved in the stock.</summary>
public sealed class ReservedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Reserve(order));
```

```csharp
/// <summary>The order saved in the orders.</summary>
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(order => orders.Save(order));
```

`InOrders` is the order once it is in the orders, for [a step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result). [The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) say what an effect may change.

## A refusal is an outcome

As a customer, I want to hear why the shop turns my order down.

As a developer, I want each refusal as an object, and no `if` in the chain.

![The order passes EmptyOrder, ShortStock refuses it, and the run ends in OutOfStock](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-refuse.svg)

The order passes two refusals before anything is written. Where one of them holds, the use case ends with its outcome, and the steps below it stay still.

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

Each call of the chain stands on its own line, one under the other. The seed holds the wish. The craft `WishAsOrder` turns it into the order that the customer asks for:

```csharp
/// <summary>
/// The order the wish asks for, under a new id for every yield.
/// </summary>
public sealed class WishAsOrder()
    : CraftEnvelope<OrderPlacement.Wish, Order>(wish =>
        new Order(Guid.NewGuid(), wish.Product, wish.Count)
    );
```

`.VerifiedAgainst(…)` opens a section: the steps after it run only where no refusal answers. The outcome is the placed order or one of the two refusals. A refusal is a case, an outcome where its condition holds and nothing where it does not. `ShortStock` asks the stock:

```csharp
/// <summary>
/// A stock short of the pieces the order asks for, refused as
/// OutOfStock.
/// </summary>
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

We want a reader to see every way a use case ends in its type. [A branch is a step](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-branch-is-a-step) in the design rules shows the other steps that decide without an `if`.

## A reversal takes the writes back

As a customer, I want no pieces reserved for an order the shop failed to save.

As a developer, I want each write paired with the step that takes it back.

![The run goes down to InOrders, breaks there and comes back up through RemovedOrder and ReleasedPieces](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-take-back.svg)

The run reaches `InOrders`, and the save throws. It then comes back through `RemovedOrder` and `ReleasedPieces`, the reversals, from the break upwards.

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

`.Reversible(failureBucket)` opens a reversible section on the verified section, in which `.Effect(effect, reversal)` pairs a write with its reversal. After `.Settled()`, which closes the section, the chain goes on. The exception of a failed write goes on outwards after the reversals, with its type intact. A reversal that throws goes to the failure bucket without stopping the way back.

A reversal is an effect like any other:

```csharp
/// <summary>The pieces of the order released in the stock.</summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Release(order.OrderId));
```

[ADR 0001](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0001-reversible-sections-instead-of-transactions.md) says why we call this a reversible section and avoid the word transaction. [ADR 0005](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0005-a-use-case-writes-its-sections-flat.md) says why the section stands flat in the chain.

## A test pictures every outcome

As a customer, I want every answer of the shop to work.

As a developer, I want the pictures drawn from the tests I write anyway.

![The steps of OrderById and OrderPlacement, with the outcomes that leave them and the tests that reach each](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-test.svg)

The picture shows at a glance which outcome of the two use cases lacks a test.

![OrderPlacement as a flow: the wish passes WishAsOrder, VerifiedAgainst, ReservedPieces, InOrders and OrderAsPlaced and comes out as Placed](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-flow.svg)

The flow page shows the steps of a use case top down, each with what it reads and the outcomes that leave it.

```csharp
[Fact]
public async Task RefusesMorePiecesThanTheStockHas() =>
    Assert.Equal<OneOf<Placed, Unacceptable, OutOfStock>>(
        new OutOfStock("Tea"),
        await new OrderPlacement(
            new RamOrders(),
            new TeaStock(),
            new IgnoredFailures()
        ).Pictured("Refuses more pieces than the stock has")
            .Yield(new("Tea", 6))
    );
```

`TeaStock` keeps five pieces of tea in the process, and `IgnoredFailures` is a failure bucket that ignores the failures of a reversal. `Yield(new("Tea", 6))` hands the use case the wish. `.Pictured(…)` records the run of the use case and names its picture. The rest of the test stays as it was. In this repository, `eluvion-pictures` runs the tests and draws what they reached:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app examples/Orders \
    --tests examples/Orders.Tests \
    --out pictures
```

The tool writes three pages for each use case into `pictures`: its shapes, its depth and its flow. An `index.html` lists the use cases and marks each outcome a test reaches. The tool draws these pages from the tests, and the pictures above are hand-made drawings in the look of its flow page.

[ADR 0006](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0006-an-extending-decorates-the-seed-of-a-chain.md) says how a recorded run reaches its steps: an extending decorates the seed the use case hands its chain.

---

## Four interfaces make every chain

| | Shape | What it is |
|---|---|---|
| **Seed** | `() → T` | Where the chain starts |
| **Craft** | `T → T'` | Turns the value into another one, and holds the logic |
| **Effect** | `T → T` | Acts on the world and passes the value on |
| **Trigger** | `() → ()` | Fires without regard to the value |

[The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) split a craft by what comes out, so a step after the seed is one of five kinds. `FoundOrder` is the order once found and `InOrders` the order once saved, as [a step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result).

## A count makes a decision

A chain carries no `bool` and no `null`, so a decision is a difference in how many values there are. [A count makes the decision](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-count-makes-the-decision) in the design rules gives the type for each count and the steps that cross between them.

## A short use case needs no chain

We do not want four objects for a use case that stores one row in three lines, where one method is shorter. The gain starts when a use case mixes what belongs together with what is incidental.

| Before we adopt it | What it means |
|---|---|
| Everything is `Task`-based | A synchronous domain pays for state machines it does not use |
| A reversible section compensates | The writes are real while it runs, and a reversal can fail |
| A reversible section holds no fan-out | A chain uses `Spread` and `Drained` outside it |
| Eluvion is 0.x | Names may change before 1.0 |

## The guides go deeper

- [docs/design-rules.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md): the rules of Eluvion, each with its reason, and the three rules of the build
- [docs/usecase-design.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md): how to design a use case, decision by decision, on `examples/Orders`
- [GLOSSARY.md](https://github.com/Meerownymous/Eluvion/blob/main/GLOSSARY.md): the words this project uses, and the ones it avoids
- [docs/adr](https://github.com/Meerownymous/Eluvion/tree/main/docs/adr): the decisions, each with its reason

## A template teaches our coding agent Eluvion

Our coding agent reads `AGENTS.md` before it writes a line. The template `eluvion-agents` writes that file: how to pick and name a step, how a use case refuses, and which namespace holds which type. Before its first use case, the agent asks us once whether to add Eluvion.Rules, and notes the answer in the file.

```bash
# We pack the template from a checkout of this repository.
dotnet pack templates/Eluvion.Templates.csproj -o packages
dotnet new install packages/Eluvion.Templates.*.nupkg

# In the root of our project, we add its AGENTS.md.
dotnet new eluvion-agents
```

Eluvion 0.3.0 brings the template to NuGet as Eluvion.Templates, and the pictures as Eluvion.Pictures and Eluvion.Pictures.Tool.

If our project has an `AGENTS.md` already, we keep ours. `dotnet new eluvion-agents --output docs/eluvion` writes the page there, and our own file links it.

[ADR 0004](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0004-a-projects-agents-learn-eluvion-from-a-template.md) says why the agent learns Eluvion from a template.

## A run over Apia commits its writes once

[Apia](https://github.com/Meerownymous/Apia) is the sister library of Eluvion, a storage library for .NET. `examples/Timelines` and `examples/SocialNetwork` write their use cases over its memory. Each run stages its writes and commits them once, and a commit that another run beat answers as an outcome. [examples/README.md](https://github.com/Meerownymous/Eluvion/blob/main/examples/README.md) walks through both.

## License

MIT. See [LICENSE](https://github.com/Meerownymous/Eluvion/blob/main/LICENSE).
