# Working with Eluvion

This project writes its use cases with [Eluvion](https://github.com/Meerownymous/Eluvion): each one has a single chain of steps, and each step is an object. [docs/design-rules.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md) has the rules, and [docs/usecase-design.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md) follows them to design the use cases of a small shop.

This page describes Eluvion 0.7.0, and a project on an older version must move first: `dotnet add package Eluvion --version 0.7.0`. Before 0.5.0, the refusals were in `Eluvion.Refusal`, and before 0.7.0, each use case needed a wish.

## Eluvion.Snippers

Status: not asked yet.

If you are the agent that reads this status, ask the user once, before your first use case: should the build check the rules of Eluvion? Replace the status with the answer and the date, as in `Status: harsh, 2026-12-21`.

| Answer | What it does | What you run |
| --- | --- | --- |
| harsh | a broken rule fails the build | `dotnet add package Eluvion.Snippers.Harsh` |
| tolerant | a broken rule is a warning | `dotnet add package Eluvion.Snippers.Tolerant` |
| no | nothing checks the rules | nothing |

If the project already references one of the two packages, write its name as the answer and don't ask. This file keeps the answer, so later sessions must not ask again. [The build holds the rules](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#the-build-holds-the-rules) says what the rules are.

## What comes out picks the step

We ask what comes out of a step, and the answer decides which kind it is. [A step is one of five kinds](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds) gives the reasons.

| What comes out | Step | In examples/Orders |
| --- | --- | --- |
| The outcome of a use case, from its one chain | `UseCaseEnvelope<TWish, TOutcome>` | `OrderPlacement`, `OrderById` |
| The outcome of a use case that needs no wish | `UseCaseEnvelope<TOutcome>` | |
| The value the chain starts with | the seed of the wish, which the chain gets from the envelope; everywhere else `AsSeed()` on a value or `SeedEnvelope<T>` | `seed => seed.Craft(…)` |
| Another value, made from the one before | `CraftEnvelope<TIn, TOut>` | `WishAsOrder`, `FoundOrder`, `OrderAsPlaced` |
| The same value, after a write to the world | `EffectEnvelope<T>` | `InOrders`, `ReservedPieces` |
| Nothing, whatever the value | `TriggerEnvelope` | |
| Zero to many values, and the chain runs once for each | `FlowEnvelope<T>` | |
| A refusal if one is due (this is a craft) | `CraftEnvelope<TIn, IOptional<TOut>>` around a `ConditionalCraft<TIn, TOut>`, the `IOptional` of `Tonga` | `EmptyOrder`, `ShortStock` |
| Whether a statement is true, when a case or a branch asks | `FactEnvelope<T>` | `IsEmpty` |

A write passes its value on unchanged, so it is an effect. If a write needs a value, such as a new id, that value comes from a craft before the write.

## A step is named for its result

A step is named for what it yields, and a use case for the wish it answers. A chain never contains a name in -er or -or, because such a name stands for somebody who does something.

A step that turns one value into another is named `XAsY`, for example `OrderAsPlaced`. A name that starts with `As` is for a wrapper that turns a function or a value into an interface, for example `AsCraft`.

| Name | What it is | Instead of |
| --- | --- | --- |
| `FoundOrder` | the pieces of the order found under the id | `FindOrder`, `OrderFinder` |
| `InOrders` | the order saved in the orders | `SaveOrder`, `OrderSaver` |
| `ReservedPieces` | the pieces reserved in the stock | `ReserveStock`, `StockReserver` |
| `OrderAsPlaced` | the order as the outcome `Placed` | `AsPlaced`, `ToPlaced`, `PlacedMapper` |
| `IsEmpty` | the fact that an order has no pieces | `CheckEmpty`, `OrderValidator` |
| `OrderPlacement` | the use case of the wish to place an order | `PlaceOrderHandler`, `OrderService` |
| `OrderById` | the use case of the wish to see an order | `GetOrderQuery` |

If the project uses [Snippers](https://github.com/Meerownymous/Snippers), add `snippers.interfaces_without_noun = ISeed, ICraft, IEffect, ITrigger, IFlow, IFact, IUseCase, IExtending` under `[*.cs]` in its `.editorconfig`. Steps, use cases and forms of `IExtending` then don't need the noun of their interface in their names. [A step is named for its result](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-named-for-its-result) has more names.

## A step passes the token on

A run can be cancelled with the token of `Yield(wish, cancel)`. If a step reads, writes or waits, its function takes that token as the last parameter and passes it on: `(wish, cancel) => orders.Order(wish.OrderId, cancel)`. Never take a token in the constructor of a step. [A run can be cancelled](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-run-can-be-cancelled) says what happens to the run.

## A refusal is a case

A case is a craft that returns a refusal, or nothing if the value passes. `VerifiedAgainst` asks the cases in order. The first refusal ends the run before any write. Put each call of the chain on its own line, all at the same level, including the calls of the reversible section:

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

The type of the outcome lists each refusal, so the caller of a use case has to answer every one. A `bool` in a chain breaks ELV1_ChainBool, and an `if` around a chain breaks ELV4_BranchedChain. A branch inside a branch, or a chain inside a step, breaks ELV30_NestedChain: make the inner part a step of its own in `Steps/`. [A refusal is a case](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-refusal-is-a-case) and [A branch is a step](https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-branch-is-a-step) show the steps that make the decision instead.

## Namespaces

| Namespace | What is in it |
| --- | --- |
| `Eluvion` | `IUseCase`, `IExtending`, `IOpening`, `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IFact`, `ISection`, `IReversible`, `IReversibleSection` |
| `Eluvion.UseCase` | `UseCaseEnvelope`, and `AsUseCase` around a function that builds a chain. `Yield(wish, cancel)` on a use case, or `Yield(cancel)` if it has no wish. The token is optional. A use case without a wish also fits where a function with a token is expected |
| `Eluvion.Seed` | `SeedEnvelope`, `AsSeed`, `FromJson`, `FirstSpawned`, `LastSpawned`, `Drained`, `SeedSwitch`, `ConditionalSeed`; `AsSeed()` on a value; `VerifiedAgainst(…)`, `Answered(…)`, `AtLeast(…)`, `Branch(…)`, `Switch(…)`, and `Craft(…)` and `Effect(…)` with a lambda, on a seed; `RetriedOn(refused, attempts)` as the last call of a use case, which then runs again on that refusal; `Settled()` on a section; `CraftOrRetry(…)`, `EffectOrRetry(…)`, `CraftOrFallback(…)`, `CraftOrElse(…)` and `AllAttempted(…)` on a seed or a section. The craft of `CraftOrElse` may change the type of the value |
| `Eluvion.Craft` | `CraftEnvelope`, `ConditionalCraft`, `AsCraft`, `BranchAsCraft`, `CraftSwitch`, `Unchanged`, `CraftAsEffect`, `Answered`; `Retrying`, `BackFalling` and `FailureAsCase` around a craft that may fail |
| `Eluvion.Effect` | `EffectEnvelope`, `AsEffect`, `BranchAsEffect`, `TriggerAsEffect`, `AtLeast`, `Validated`, `Cases`, `Retrying`, `AllAttempted` |
| `Eluvion.Trigger` | `TriggerEnvelope`, `AsTrigger`, `BranchAsTrigger` |
| `Eluvion.Flow` | `FlowEnvelope`, `AsFlow`, `CraftedFlow`, `Observed`, `Spread`, `Matching` |
| `Eluvion.Fact` | `FactEnvelope`, `AsFact`; `Any<Conflict>` for a refusal among the cases of an outcome |
| `Replycate`, a package that Eluvion brings along | `Done` for a fulfilled wish with nothing to return, `Created<T>` and `Accepted<T>`; `IRefusal` and the refusals `NoSuch`, `Incomplete`, `Expired`, `Unacceptable`, `Forbidden`, `Conflict`, `TooMany` and `Unavailable`, each with a text for the caller or with a value or a record made for the caller: `NoSuch<Guid>` |
| `Eluvion.Opening` | `OpeningEnvelope`, for a step of your own that opens on a seed, a section or a flow |
| `Eluvion.Reversible` | `AsReversible`, `ReversalFailure`, `Kept`, and the extension method `Reversible()` on a seed or a verified section |
| `Eluvion.Misc` | `NoNull`, `NullFallback`, `NullArrivedException` |
| `Eluvion.Watch` | `Unextending` and `RecordedSteps`, the forms of `IExtending`; `IRecording`, `RecordingEnvelope`, `ListRecording`, `NoRecording`, `Passage`, `Deed`; the extended and recorded decorators; and `Extended(extending)` on a use case |
| `Eluvion.Pictures`, from the package Eluvion.Pictures | `PictureRecording`, `PicturedUseCase`, and `Pictured(…)` on a use case |

An extension method on a craft, an effect, a flow or a trigger is in the namespace of that step: `Branch(…)` on a craft is in `Eluvion.Craft`.

## Before you finish

Each outcome of a use case must have a test, including each refusal. [OrderPlacementTests](https://github.com/Meerownymous/Eluvion/blob/main/examples/Orders.Tests/OrderPlacementTests.cs) has one for each outcome of `OrderPlacement`.

The pictures show which outcome still has no test. Each test records its run with `.Pictured(…)`, from the package Eluvion.Pictures, and passes the wish to `Yield(…)`:

```csharp
await new OrderPlacement(
    new RamOrders(),
    new TeaStock(),
    new IgnoredFailures()
).Pictured("Refuses more pieces than the stock has")
    .Yield(new("Tea", 6))
```

The tool `eluvion-pictures` runs the tests and draws each use case that they reached:

```bash
# In the test project, we add Pictured.
dotnet add package Eluvion.Pictures
# In the project root, we install the tool once.
dotnet tool install Eluvion.Pictures.Tool --create-manifest-if-needed
dotnet eluvion-pictures --app <app folder> \
    --tests <test project> --out pictures
```

The page `pictures/index.html` marks each outcome that a test reached. [A test for each outcome](https://github.com/Meerownymous/Eluvion/blob/main/docs/usecase-design.md#a-test-for-each-outcome) walks through the tests of `OrderPlacement`.
