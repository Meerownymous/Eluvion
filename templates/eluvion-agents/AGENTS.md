# Working with Eluvion

This project writes its use cases with [Eluvion](https://github.com/Meerownymous/Eluvion), each holding one chain of steps that are objects. [docs/design-rules.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) holds the rules that [docs/usecase-design.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md) follows in designing the use cases of a small shop.

This page describes Eluvion 0.3.0. Eluvion 0.2.0 lacks flows, facts, refusals and the reversible section, so a project on it moves to 0.3.0 first: `dotnet add package Eluvion --version 0.3.0`.

## Eluvion.Rules

Status: not asked yet.

The agent that reads this status asks the user once, before its first use case: shall Eluvion.Rules fail the build on ELV1, ELV4 and ELV14? It writes the answer and the date in place of the status, as in `Status: yes, 2026-12-21`. On yes, it runs `dotnet add package Eluvion.Rules` and adds these lines to the `.editorconfig` of the project:

```ini
[*.cs]
dotnet_diagnostic.ELV1.severity = error
dotnet_diagnostic.ELV4.severity = error
dotnet_diagnostic.ELV14.severity = error
```

On no, it changes nothing else. Where the project references Eluvion.Rules already, the agent writes yes and asks nobody. This file keeps the answer, so a later session asks no more. [The build holds three rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#the-build-holds-three-rules) says what each rule flags.

## What comes out picks the step

We ask what a step gives, and the answer picks its kind. [A step is one of five kinds](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) gives the reasons.

| What comes out | Step | In examples/Orders |
| --- | --- | --- |
| The outcome of a use case, from the one chain it holds | `UseCaseEnvelope<TWish, TOutcome>` | `OrderPlacement`, `OrderById` |
| The value the chain starts with | the seed of the wish, handed to the chain; `AsSeed()` on a value or `SeedEnvelope<T>` elsewhere | `seed => seed.Craft(…)` |
| Another value, made of the one before | `CraftEnvelope<TIn, TOut>` | `WishAsOrder`, `FoundOrder`, `OrderAsPlaced` |
| The same value, after a write to the world | `EffectEnvelope<T>` | `InOrders`, `ReservedPieces` |
| Nothing, whatever the value | `TriggerEnvelope` | |
| Nought to many values, the chain running once for each | `FlowEnvelope<T>` | |
| A refusal where one is due, a craft | `CraftEnvelope<TIn, IOptional<TOut>>` around a `ConditionalCraft<TIn, TOut>`, the `IOptional` of `Tonga` | `EmptyOrder`, `ShortStock` |
| Whether a statement holds, asked by a case or a branch | `FactEnvelope<T>` | `IsEmpty` |

A write hands its value on unchanged, so it is an effect. A value that a write needs, such as a new id, comes from a craft ahead of the write.

## A step is named for its result

A step is named for what it yields, and a use case for the wish it answers. A name in -er or -or names a doer, and a chain holds none.

A step that turns one value into another is named `XAsY`, as `OrderAsPlaced`. A leading `As` names a wrapper that makes a function or a value into an interface, as `AsCraft`.

| Name | What it is | Instead of |
| --- | --- | --- |
| `FoundOrder` | the order found under the id | `FindOrder`, `OrderFinder` |
| `InOrders` | the order saved in the orders | `SaveOrder`, `OrderSaver` |
| `ReservedPieces` | the pieces reserved in the stock | `ReserveStock`, `StockReserver` |
| `OrderAsPlaced` | the order as the outcome `Placed` | `AsPlaced`, `ToPlaced`, `PlacedMapper` |
| `IsEmpty` | the fact that an order holds no piece | `CheckEmpty`, `OrderValidator` |
| `OrderPlacement` | the use case of the wish to place an order | `PlaceOrderHandler`, `OrderService` |
| `OrderById` | the use case of the wish to see an order | `GetOrderQuery` |

A project with [Snippers](https://github.com/Meerownymous/Snippers) frees its steps, use cases and forms of `IExtending` from the noun of their interface. It writes `snippers.interfaces_without_noun = ISeed, ICraft, IEffect, ITrigger, IFlow, IFact, IUseCase, IExtending` under `[*.cs]` in its `.editorconfig`. [A step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result) has more names.

## A refusal is a case

A case is a craft that answers a refusal, or nothing where the value passes. `VerifiedAgainst` asks the cases in order, until the first refusal ends the run before any write. Each call of the chain stands on a line of its own at one level, those of the reversible section included:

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

`.Reversible(failureBucket)` pairs each write with its reversal. A reversal that throws goes to the failure bucket.

`ShortStock` refuses an order for more pieces than the stock has:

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

The outcome of a use case lists each refusal, so its caller answers every one. A `bool` in a chain breaks ELV1, and an `if` around a chain breaks ELV4. [A refusal is a case](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-refusal-is-a-case) and [A branch is a step](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-branch-is-a-step) show the steps that decide in their place.

## Namespaces

| Namespace | Holds |
| --- | --- |
| `Eluvion` | `IUseCase`, `IExtending`, `IOpening`, `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact`, `ISection`, `IReversible`, `IReversibleSection` |
| `Eluvion.UseCase` | `UseCaseEnvelope`, and `Yield(wish)` on a use case |
| `Eluvion.Seed` | `SeedEnvelope`, `AsSeed`, `FromJson`, `FirstSpawned`, `LastSpawned`, `Drained`, `SeedSwitch`, `ConditionalSeed`; `AsSeed()` on a value; `VerifiedAgainst(…)`, `Answered(…)`, `AtLeast(…)`, `Branch(…)`, `Switch(…)`, and `Craft(…)` and `Effect(…)` with a lambda, on a seed; `Settled()` on a section; `CraftOrRetry(…)`, `EffectOrRetry(…)`, `CraftOrFallback(…)` and `CraftOrElse(…)` on a seed or a section |
| `Eluvion.Craft` | `CraftEnvelope`, `ConditionalCraft`, `AsCraft`, `BranchAsCraft`, `CraftSwitch`, `Unchanged`, `CraftAsEffect`, `Answered`; `Retrying`, `BackFalling` and `FailureAsCase` around a craft that may fail |
| `Eluvion.Effect` | `EffectEnvelope`, `AsEffect`, `BranchAsEffect`, `TriggerAsEffect`, `AtLeast`, `Validated`, `Cases`, `Retrying` |
| `Eluvion.Trigger` | `TriggerEnvelope`, `AsTrigger`, `BranchAsTrigger` |
| `Eluvion.Flow` | `FlowEnvelope`, `AsFlow`, `CraftedFlow`, `Observed`, `Spread`, `Matching` |
| `Eluvion.Fact` | `FactEnvelope`, `AsFact` |
| `Eluvion.Reversible` | `AsReversible`, `ReversalFailure`, `Kept`, and the extension method `Reversible()` on a seed or a verified section |
| `Eluvion.Misc` | `NoNull`, `NullFallback`, `NullArrivedException` |
| `Eluvion.Watch` | `Unextending` and `RecordedSteps`, the forms of `IExtending`; `IRecording`, `ListRecording`, `NoRecording`, `Passage`, `Deed`; the extended and recorded decorators; and `Extended(extending)` on a use case |
| `Eluvion.Pictures`, from the package Eluvion.Pictures | `PictureRecording`, `PicturedUseCase`, and `Pictured(…)` on a use case |

An extension method on a craft, an effect, a flow or a trigger lives in the namespace of that step: `Branch(…)` on a craft is in `Eluvion.Craft`.

## Before you finish

Each outcome of a use case has a test, each refusal included. [OrderPlacementTests](https://github.com/Meerownymous/Eluvion/blob/main/examples/Orders.Tests/OrderPlacementTests.cs) has one for each outcome of `OrderPlacement`.

A picture shows which outcome still lacks a test. Each test records its run with `.Pictured(…)`, from the package Eluvion.Pictures, and hands `Yield(…)` the wish:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Pictured("Refuses more pieces than the stock has")
    .Yield(new("Tea", 6))
```

The tool `eluvion-pictures` runs the tests and draws each use case they reached:

```bash
# In the test project, we add Pictured.
dotnet add package Eluvion.Pictures
# In the project root, we install the tool once.
dotnet tool install Eluvion.Pictures.Tool --create-manifest-if-needed
dotnet eluvion-pictures --app <app folder> \
    --tests <test project> --out pictures
```

The page `pictures/index.html` marks each outcome a test reached. [A test for each outcome](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-test-for-each-outcome) walks through the tests of `OrderPlacement`.
