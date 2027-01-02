[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)

# Eluvion

Use cases as objects, for .NET.

With Eluvion, you write a use case as one chain of small objects, the steps. Each step is named for what it yields, and you read them from top to bottom, in the order they run.

You get [Eluvion 0.2.0](https://www.nuget.org/packages/Eluvion/0.2.0) for net9.0 from NuGet:

```bash
dotnet add package Eluvion
```

That release doesn't have refusals, reversals or pictures yet, and [the agents template](#a-template-teaches-our-coding-agent-eluvion) is missing too. The template writes an `AGENTS.md` for the coding agents of your project. This page shows the code of this repository, which targets net10.0.

On this page, we follow one order through a small shop, [examples/Orders](https://github.com/Meerownymous/Eluvion/tree/main/examples/Orders), and find, place, refuse, take back and test it.

## A seed and a craft find an order

As a customer, I want to see my order again.

As a developer, I want a name for each step that finds the order.

![The wish is the seed, and FoundOrder turns it into the ordered pieces or NoSuchOrder](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-read.svg)

The chain starts at the top with the seed, which is the wish with the id of the order. Below it, the craft `FoundOrder` turns the wish into the ordered pieces.

The shop accesses its orders through its own interface:

```csharp
public interface IOrders
{
    /// <summary>
    /// Order with this id, or NoSuchOrder if there is none.
    /// </summary>
    Task<OneOf<Order, NoSuchOrder>> Order(
        Guid orderId, CancellationToken cancel = default
    );

    /// <summary>Saves the order under its id.</summary>
    Task Save(Order order, CancellationToken cancel = default);

    /// <summary>
    /// Removes the order with this id, if there is one.
    /// </summary>
    Task Remove(Guid orderId);
}
```

`OneOf<Order, NoSuchOrder>` comes from the OneOf package and contains one of the two. So a missing order is a value that goes through the chain like any other.

The use case is a class that passes its chain to `UseCaseEnvelope`. The envelope gives the chain its seed, made from the wish. It has a record for what comes in and one for what goes out, with only the values that the caller needs:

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

The constructor takes what the use case needs, which is the orders here. The craft looks up the id in them and packs what it finds into `OrderedPieces`. It also passes on `cancel`, the token that [can cancel the run](#a-caller-can-cancel-the-run):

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

You can build a use case anywhere and pass it around, because it reads nothing until you call `Yield(new(orderId))` with the wish. [The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) show the shape of each kind of step.

## An effect writes the order

As a customer, I want to place an order.

As a developer, I want each write to be its own step, named for what it leaves behind.

![The order passes ReservedPieces and InOrders and comes out unchanged](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-write.svg)

The order goes through `ReservedPieces`, then through `InOrders`, and comes out unchanged. In `OrderPlacement`, both only run if none of the refusals from the next section applies, and `OrderAsPlaced` then turns the order into `Placed`.

An effect changes something in the outside world, here with one call on an interface, and passes the value on unchanged:

```csharp
/// <summary>
/// Effect that reserves the pieces of the order in the stock.
/// </summary>
public sealed class ReservedPieces(IStock stock)
    : EffectEnvelope<Order>(
        (order, cancel) => stock.Reserve(order, cancel)
    );
```

```csharp
/// <summary>Effect that saves the order.</summary>
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(
        (order, cancel) => orders.Save(order, cancel)
    );
```

After `InOrders`, the order is in the orders, because [a step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result). [The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) say what an effect may change.

## A refusal is an outcome

As a customer, I want to hear why the shop turns my order down.

As a developer, I want each refusal to be an object, with no `if` in the chain.

![The order passes EmptyOrder, ShortStock refuses it, and the run ends in OutOfStock](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-refuse.svg)

The order has to pass two refusals before anything is written. If one of them applies, the use case ends with its outcome, and the steps below it don't run.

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

Each call of the chain is on its own line. The seed contains the wish, and the craft `WishAsOrder` turns it into the order that the customer asks for:

```csharp
/// <summary>
/// Order that the wish asks for, with a new id at every yield.
/// </summary>
public sealed class WishAsOrder()
    : CraftEnvelope<OrderPlacement.Wish, Order>(wish =>
        new Order(Guid.NewGuid(), wish.Product, wish.Count)
    );
```

`.VerifiedAgainst(…)` opens a section. The steps after it only run if no refusal applies, so the outcome is the placed order or one of the two refusals.

A refusal is a case: it gives an outcome if its condition is true, and nothing if it isn't. `ShortStock` asks the stock:

```csharp
/// <summary>
/// OutOfStock if the stock has fewer pieces than the order asks
/// for.
/// </summary>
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

This way, the type of a use case shows you every way it can end. The other steps that decide without an `if` are in the design rules, under [A branch is a step](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-branch-is-a-step).

## A reversal takes the writes back

As a customer, I don't want pieces to stay reserved for an order that the shop failed to save.

As a developer, I want each write paired with the step that takes it back.

![The run goes down to InOrders, breaks there and comes back up through RemovedOrder and ReleasedPieces](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-take-back.svg)

The run reaches `InOrders`, and saving throws an exception. From there, the run goes back up through the two reversals, `RemovedOrder` and `ReleasedPieces`.

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

| Call | What it does |
| --- | --- |
| `.Reversible(failureBucket)` | opens a reversible section on the verified section |
| `.Effect(effect, reversal)` | pairs a write with its reversal |
| `.Settled()` | closes the section, and the chain goes on |

If a write fails, the reversals run first. Then the caller gets the exception. If a reversal throws too, its failure goes to the failure bucket, and the remaining reversals still run.

A reversal is an effect like any other:

```csharp
/// <summary>
/// Effect that releases the pieces of the order in the stock.
/// </summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Release(order.OrderId));
```

[ADR 0001](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0001-reversible-sections-instead-of-transactions.md) says why we call this a reversible section and avoid the word transaction. [ADR 0005](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0005-a-use-case-writes-its-sections-flat.md) says why you write the section flat in the chain.

## A caller can cancel the run

As a customer, I want to leave the page before my order shows up.

As a developer, I want the server to stop working for a page that nobody sees.

`Yield` takes a `CancellationToken` as its last, optional parameter. ASP.NET gives your endpoint one for each request, and you pass it on with `Yield(new(orderId), cancel)`. Every step gets the token, and `FoundOrder` passes it on to the orders:

```csharp
await orders.Order(wish.OrderId, cancel)
```

After you cancel, no new step starts, and the caller gets an `OperationCanceledException`. If the run is inside a reversible section, the reversals run first. [ADR 0007](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0007-each-step-takes-the-token-of-its-run.md) explains how the token gets from step to step.

## A test pictures every outcome

As a customer, I want the shop to work, whatever it answers.

As a developer, I want the pictures drawn from the tests I write anyway.

![The steps of OrderById and OrderPlacement, with the outcomes that leave them and the tests that reach each](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-test.svg)

In this picture, you see at a glance if an outcome of the two use cases has no test.

![OrderPlacement as a flow: the wish passes WishAsOrder, VerifiedAgainst, ReservedPieces, InOrders and OrderAsPlaced and comes out as Placed](https://raw.githubusercontent.com/Meerownymous/Eluvion/main/docs/images/orders-flow.svg)

The flow page shows the steps of a use case from top to bottom, with what each step reads and its possible outcomes.

```csharp
[Fact]
public async Task RefusesMorePiecesThanTheStockHas() =>
    Assert.Equal<
        OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>
    >(
        new OutOfStock("Tea"),
        await new OrderPlacement(
            new RamOrders(),
            new TeaStock(),
            new IgnoredFailures()
        ).Pictured("Refuses more pieces than the stock has")
            .Yield(new("Tea", 6))
    );
```

`TeaStock` keeps five pieces of tea in memory, and `IgnoredFailures` is a failure bucket that ignores failed reversals. `Yield(new("Tea", 6))` runs the use case with the wish. You only add `.Pictured(…)` to your test: it records the run and gives its picture a name. In this repository, `eluvion-pictures` runs the tests and draws what they reached:

```bash
dotnet run --project src/Eluvion.Pictures.Tool -- \
    --app examples/Orders \
    --tests examples/Orders.Tests \
    --out pictures
```

The tool writes three pages for each use case into `pictures`: its shapes, its depth and its flow. An `index.html` lists the use cases and marks each outcome that a test reaches. The tool draws all of these from the tests, but we drew the pictures above by hand, in the style of its flow page.

[ADR 0006](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0006-an-extending-decorates-the-seed-of-a-chain.md) explains how the recording gets to the steps: an extending decorates the seed that the use case gives to its chain.

---

## Four interfaces make every chain

| | Shape | What it is |
|---|---|---|
| **Seed** | `() → T` | Where the chain starts |
| **Craft** | `T → T'` | Turns the value into another one, and contains the logic |
| **Effect** | `T → T` | Changes the outside world and passes the value on |
| **Trigger** | `() → ()` | Fires without looking at the value |

[The design rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) divide crafts by what comes out of them, so every step after the seed is one of five kinds. `FoundOrder` gives you the order it found, and after `InOrders` the order is saved, because [a step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result).

## A count makes a decision

A chain never passes on a `bool` or a `null`. It decides by how many values it passes on: none, one or several. In the design rules, [A count makes the decision](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-count-makes-the-decision) lists the type for each count and the steps that convert between them.

## A short use case needs no chain

If your use case stores one row in three lines, four objects are too many. One method is shorter. Eluvion starts to pay off when a use case mixes its real logic with incidental details.

| Before you adopt it | What it means |
|---|---|
| Everything is `Task`-based | If your domain is synchronous, you pay for state machines you don't need |
| A reversible section compensates | The writes are real while it runs, and a reversal can fail |
| A reversible section can't fan out | You use `Spread` and `Drained` outside of it |
| Eluvion is 0.x | Names may change before 1.0 |

## The guides go deeper

- [docs/design-rules.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md): the rules of Eluvion, each with its reason, and what the build checks of them
- [docs/usecase-design.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md): how to design a use case, decision by decision, on `examples/Orders`
- [Eluvion.Pushkin](https://github.com/Meerownymous/Eluvion/blob/main/src/Eluvion.Pushkin/README.md): a package with a step that sends a push to a phone
- [GLOSSARY.md](https://github.com/Meerownymous/Eluvion/blob/main/GLOSSARY.md): the words we use in this project, and the ones we avoid
- [docs/adr](https://github.com/Meerownymous/Eluvion/tree/main/docs/adr): the decisions, each with its reason

## A template teaches our coding agent Eluvion

Your coding agent reads `AGENTS.md` before it writes a line. The template `eluvion-agents` creates that file for you. It explains how to pick and name a step, how a use case refuses, and which namespace each type is in. Before its first use case, the agent asks you once if it should add Eluvion.Snippers, and writes down your answer.

```bash
# Pack the template from a checkout of this repository.
dotnet pack templates/Eluvion.Templates.csproj -o packages
dotnet new install packages/Eluvion.Templates.*.nupkg

# In the root of your project, add its AGENTS.md.
dotnet new eluvion-agents
```

With Eluvion 0.3.0, the template comes to NuGet as Eluvion.Templates, and the pictures as Eluvion.Pictures and Eluvion.Pictures.Tool.

If your project already has an `AGENTS.md`, keep it. Run `dotnet new eluvion-agents --output docs/eluvion` to write the page into that folder, and link to it from your own file.

[ADR 0004](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0004-a-projects-agents-learn-eluvion-from-a-template.md) says why the agent learns Eluvion from a template.

## A run over Apia commits its writes once

[Apia](https://github.com/Meerownymous/Apia) is the sister library of Eluvion, a storage library for .NET. Its package `Apia.Eluvion` has the steps that write to its memory. Each run commits its writes once, and its outcome says if another run was faster.

| Example in Apia | What it shows |
| --- | --- |
| [Timelines.Eluvion](https://github.com/Meerownymous/Apia/tree/main/examples/Timelines.Eluvion) | places, links, texts and images in timelines, with tags |
| [SocialNetwork.Eluvion](https://github.com/Meerownymous/Apia/tree/main/examples/SocialNetwork.Eluvion) | members who follow each other, post, comment and like |

If another run was faster, a use case such as `PostTagging` can run again on a new branch, with [`RetryingWhen`](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#an-outdated-outcome-runs-the-use-case-again).

## License

MIT. See [LICENSE](https://github.com/Meerownymous/Eluvion/blob/main/LICENSE).
