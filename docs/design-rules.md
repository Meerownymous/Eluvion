# Design rules

These rules apply to every use case built on Eluvion. The general C# rules of [Snippers](https://github.com/Meerownymous/Snippers/tree/main/docs/rules) apply too, and each of those has its own page. [usecase-design.md](usecase-design.md) shows how we use the rules on this page to design one use case.

| Id | Rule | Section |
| --- | --- | --- |
| ELV1_ChainBool | No `bool` travels a chain | [A count makes the decision](#a-count-makes-the-decision) |
| ELV2 | No `null` travels a chain | [Null stops at the boundary](#null-stops-at-the-boundary) |
| ELV3 | No logic hides outside the steps | [A count makes the decision](#a-count-makes-the-decision) |
| ELV4_BranchedChain | No `if`, `switch` or `?:` decides the shape of a chain | [A branch is a step](#a-branch-is-a-step) |
| ELV5 | A step either transforms, selects, expands, acts or fires | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| ELV6 | A step is named for its result | [A step is named for its result](#a-step-is-named-for-its-result) |
| ELV8 | No class takes the bare name of an interface or a namespace | [A step is named for its result](#a-step-is-named-for-its-result) |
| ELV10 | A step implements an interface of Eluvion before one of its own | [An object is built once](#an-object-is-built-once) |
| ELV13 | Nothing changes after it is built | [An object is built once](#an-object-is-built-once) |
| ELV14_SmartRun | A smart only wraps | [A smart only wraps](#a-smart-only-wraps) |
| ELV19 | An exception type ends in `Exception` | [A fact is asked](#a-fact-is-asked) |
| ELV25_ForeignRecord | A use case declares its own input and outcome | [A use case packs its data anew](#a-use-case-packs-its-data-anew) |
| ELV26_ScatteredPart | The parts of an input or an outcome are nested in it | [A use case packs its data anew](#a-use-case-packs-its-data-anew) |
| ELV27_SurplusNesting | A use case shows only its input and its outcome | [A use case packs its data anew](#a-use-case-packs-its-data-anew) |
| ELV28_StoredRecord | A stored record stays behind its boundary | [A use case packs its data anew](#a-use-case-packs-its-data-anew) |
| ELV29_UnusableOption | An option does something | [The build holds the rules](#the-build-holds-the-rules) |
| ELV30_NestedChain | No branching contains another one, and no step contains a chain | [A use case holds one chain](#a-use-case-holds-one-chain) |

The missing ids are in Snippers.

A rule about a chain only applies to the chain. Inside the method of a single step, an `if`, a `bool` and a loop are ordinary C#, and you can use them.

## A step is one of five kinds

A use case has one chain of steps, and one `Yield(…)` runs it. A seed starts it with one value, `() → T`. A flow starts it with 0..n values. Every step after the start is one of five kinds (ELV5), and you choose the kind by what comes out:

| Kind | Interface | Shape | What comes out |
| --- | --- | --- | --- |
| Transform | `ICraft` | `T → T'` | the value, changed in type or content |
| Select | `ICraft` | `T → 0..1 T` | the value if a statement about it is true, otherwise none |
| Expand | `ICraft` | `T → 0..n T'` | as many values as the step finds |
| Effect | `IEffect` | `T → T` | the same value, after a write to the outside world |
| Trigger | `ITrigger` | `() → ()` | the same value, after an event or a notification was fired |

An effect changes a database or a cache, for example, and passes the value on unchanged. A trigger fires without the value, and the value waits.

An effect writes, a craft transforms, and no step does both. If a write needs a value, such as an id, a craft before the write creates it:

```csharp
// A craft that writes and returns its input hides the write
public sealed class StoredOrder(IOrders orders)
    : CraftEnvelope<Order, Order>(async (order, cancel) =>
    {
        await orders.Save(order, cancel);
        return order;
    });

// The same write as an effect
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(
        (order, cancel) => orders.Save(order, cancel)
    );
```

A class implements one kind of step, because [SNIP1002_InterfaceCount](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1002_InterfaceCount.md) allows it only one interface. If you need one kind of step in the place of another, use a bridge from the library:

```csharp
// An effect where a craft is needed
ICraft<Order, Order> reserved =
    new Unchanged<Order>(new ReservedPieces(stock));

// A craft where an effect is needed, its result is dropped
IEffect<Order> found =
    new CraftAsEffect<Order, Customer>(new OrderCustomer(customers));

// An effect or a trigger before a craft, combined into one craft.
// It is for parts of the library that take a craft.
// A use case chains the two instead.
ICraft<Order, Invoice> invoiced =
    new Effected<Order, Invoice>(
        new InOrders(orders),
        new OrderAsInvoice()
    );
```

## A count makes the decision

A chain answers a question with a number of values. If a condition is true, there is one value. If it is false, there is none, and several matches give several values (ELV3).

An Expand creates that number. This step returns the post if the user may delete it, and the chain runs once for each post it gets:

```csharp
static IEnumerable<Post> PostsDeletableBy(User user, Post post)
{
    if (post.AuthorId == user.Id || user.IsAdmin)
        yield return post;
}
```

A Select reduces a flow to the values for which a fact is true. That step is `Matching`, so you can select with the same facts that you validate with:

```csharp
seed.Spread().Matching(new IsDeletableBy(user))
```

Use a fact if a chain also validates against it. Use an Expand if the step builds what it passes on. Either way, the question is asked for each value at yield, and no step asks whether anything was found.

The type says how many values there are:

| Type | Values |
| --- | --- |
| `ISeed<T>` | exactly one |
| `IFlow<T>` | 0..n, and the chain runs once per value |
| `IOptional<T>` of Tonga | 0..1 |

To convert between them, use one of these steps:

| Step | Conversion |
| --- | --- |
| `Spread` | `ISeed<IEnumerable<T>>` or `ISeed<IAsyncEnumerable<T>>` → `IFlow<T>` |
| `FirstSpawned`, `LastSpawned` | `IFlow<T>` → `ISeed<IOptional<T>>` |
| `Drained` | `IFlow<T>` → `ISeed<IEnumerable<T>>` |

An empty flow is a normal outcome: nothing matched, so nothing runs. If a use case reacts to it, the reaction is one more step, which stops the run or yields something else.

If the reaction depends on how many values there are, that step is `AtLeast`. It is an effect that takes the bound and both reactions, so a chain can't have only one of them:

```csharp
.Drained()
.AtLeast(1, onMet: new Stored(repo), onShort: new NothingFound(log))
```

The library lets the caller decide whether too few values are an error. The value of a chain is never a `bool`: no `ISeed<bool>`, no `ICraft<T, bool>` (ELV1_ChainBool).

## A branch is a step

If a use case branches, the branch is a step of the chain (ELV4_BranchedChain). It takes both paths as parameters, so the code doesn't compile if you forget one:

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

You can call `.Branch(…)` on a seed, a craft, a flow, an effect and a trigger:

| Both paths are | You get | What happens to the value |
| --- | --- | --- |
| effects | a `BranchAsEffect` | it stays the same |
| triggers | a `BranchAsTrigger` | it stays the same |
| crafts with the same result type | a `BranchAsCraft` | it becomes the result of the craft |

The branch checks its condition at every yield. If the condition changes later, the same chain takes the other path. A path never branches again (ELV30_NestedChain). A branch has two paths, so use a switch for more cases:

| Step | Picks |
| --- | --- |
| `SeedSwitch` | the first seed whose condition is true |
| `CraftSwitch`, `.Switch(…)` | the first case that gives a result for the value, or the `otherwise` craft if none does |

A case is a Select with `0..1` results, a `ConditionalCraft`, a `ConditionalSeed` or a class whose envelope contains one. It is named for the situation it handles.

If two paths yield different types, the result is a union, and `Cases` gives each case its own effect. Each effect then takes its concrete type, and you can test it separately:

```csharp
.Effect(
    new Cases<Approvable, Declined>(
        approvable => new InApprovalQueue(queue),
        declined => new InDeclineLog(log)
    )
)
```

## A refusal is a case

If we store an outcome, forward it or send it as an answer, it is a value in a union. A failure that nobody expects is an exception.

To check for refusals before the rest of a chain, open a section with `.VerifiedAgainst(…)`. You write the steps flat after it, and they run only if no refusal applies:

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

A craft case gets the value and may ask the outside world about it, as `ShortStock` asks the stock. A seed case, a `ConditionalSeed`, only knows what it was built with.

| Step | What it does |
| --- | --- |
| `.Settled()` | finishes the section. If you pass a section to `UseCaseEnvelope`, it does this for you |
| `.Answered(…)` | finishes the section with one answer for each case of a `OneOf` outcome |
| `.CraftOrElse(craft, answer)` | runs a craft that can have another result, such as a write that comes too late because another run was faster. For that other result, `answer` gets the value that the craft took and the other result, and makes the outcome. To pass a refusal on, write `(_, conflict) => conflict`. The craft may change the type of the value. After it, the chain holds the outcome, so make it the last step |

Here the chain has a `Tag` before the commit and `Done` after it. A refusal of the commit takes its place beside the others:

```csharp
// PostTagging answers OneOf<Done, NoSuch<Guid>, Conflict>
seed
    .VerifiedAgainst(new UnknownPost(branch))
    .Craft(new WishAsTag())
    .Effect(new InBranch<Tag>(branch))
    .CraftOrElse(
        new CommittedBranch(
            branch,
            new Conflict("The post changed in the meantime.")
        ),
        (_, conflict) => conflict
    )
```

`CommittedBranch` comes from the package `Apia.Eluvion`, as [An outdated outcome runs the use case again](#an-outdated-outcome-runs-the-use-case-again) says.

The refusals that apps share come from the package [Replycate](https://github.com/Meerownymous/Replycate), which Eluvion brings along. Write `using Replycate;` to use them. The kind tells the caller what to do, and the content says what it is about:

| Refusal | What it says |
| --- | --- |
| `NoSuch` | Nothing has the name or the id in the wish |
| `Incomplete` | It is there but not complete yet, so the caller can try again later |
| `Expired` | It was there or valid once, but no longer |
| `Unacceptable` | The wish breaks a rule, so the caller has to change it |
| `Forbidden` | This person may not do it |
| `Conflict` | The wish no longer fits the data, for example because somebody else was faster |
| `TooMany` | A limit is reached |
| `Unavailable` | Something that the wish needs doesn't answer, so the caller can try again later |

Fill each kind with a text, a value or a record of your own:

```csharp
new Unacceptable("A post needs a text.")

new NoSuch<Guid>(like.PostId)

new Unacceptable<SensorFault>(new SensorFault(name, reason))
```

| Situation | Take |
| --- | --- |
| the caller only shows the reason | a text |
| the caller reads a part of it, such as the field to mark | a record of your own |
| a union has the same kind twice | a record of your own for each, such as `NoSuch<MissingPost>` and `NoSuch<MissingTimeline>`, so that the caller can tell them apart |
| none of the kinds says what the caller can do | a refusal of your own, such as `OutOfStock` |

The caller reads whatever you put in. Never use the message of an exception, a stored entity or its id type: hand out the `Guid` of a `PostId`.

Replycate also has the good answers that apps share. Use them if plain data doesn't say enough:

| Answer | What it says |
| --- | --- |
| `Done` | The wish is fulfilled, and there is nothing to return |
| `Created<T>` | The wish made something new, and the content is what the caller needs of it |
| `Accepted<T>` | The work still runs, and the content is what the caller needs to ask for it |

`IRefusal` marks the common refusals, and `Content()` returns what you put in. A refusal of your own can implement it too:

| The HTTP answer to your refusal | `IRefusal` |
| --- | --- |
| is the same in the whole app, such as 409 for `OutOfStock` | yes, and AspDeck.Eluvion answers it in one place |
| depends on the route | no, and each route names its answer |

| Mind | Because |
| --- | --- |
| without AspDeck.Eluvion, send `Content()` and not the refusal itself | the refusal itself becomes `{}` in JSON |
| `new Conflict()` has the empty text as its content, which means that no reason is given | a library that finds a conflict doesn't know the words of your app. If you want to give a reason, pass your own text |
| every other kind needs a content, or the code doesn't compile | the caller has to know what the refusal is about |
| write `Replycate.Conflict` or an alias beside `using Microsoft.AspNetCore.Http.HttpResults` | ASP.NET has a `Conflict`, a `Created<T>` and an `Accepted<T>` in that namespace too, so the name alone is ambiguous |

### A new kind of refusal

The collection grows. If another app would refuse for the same reason as yours, propose the kind for Replycate. Its `AGENTS.md` says what a new kind needs.

## A chain meets a failing step

A database or a service fails now and then. The chain says right at the step what happens then. A `try` around the `Yield()` would hide it:

| The failure | Step | What it does |
| --- | --- | --- |
| goes away by itself, such as a lost connection | `.CraftOrRetry(craft, attempts)`, `.EffectOrRetry(effect, attempts)` | runs the step again immediately. The first run counts as an attempt, and if the last attempt fails, its exception is thrown |
| still leaves another answer that is good enough | `.CraftOrFallback(craft, fallback)` | goes on with the value of a function, or with another craft that takes the same input |
| belongs to one of many values, and the others don't depend on it | `.AllAttempted(effect)` | applies the effect to every value sequentially. If some fail, it then throws an `AggregateException` with all failures |
| is an answer the caller has to know | `.CraftOrElse(craft, failureAsCase)` | turns the exception type that the function takes, subclasses included, into a case of the outcome. Every other exception passes through |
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

A flow with `.Spread().Effect(…)` stops at the first value that fails. The effect can't collect the failures instead: it sees one value and never the end, so they would get lost. With `AllAttempted`, one unreachable customer doesn't keep the others from their reminder:

```csharp
seed
    .Craft(new CustomersWithDebt(invoices))
    .AllAttempted(new RemindedCustomer(mail))
```

An exception that a chain mentions belongs to the domain, because the use case knows nothing about HTTP or databases. The service is behind an interface of the domain, so `PaidPrice` takes an `IBank`. The HTTP implementation translates: it catches what its client throws, including a timeout, and throws a `BankDownException`.

| Before you use it | What it means |
| --- | --- |
| a retry of an effect | A write can fail after it has reached the store, so a second one must do no harm |
| a fallback | It swallows the exception, so no caller finds out about the failure |
| `AllAttempted` | A timeout counts as a failure like any other, and so does an exception of a lazy sequence, which ends it. If the run is cancelled, no further value starts |
| a retry or a fallback | An `OperationCanceledException` passes through. If a client throws it for a timeout, the implementation must translate it first |

You can make these calls on a seed and on a section. Elsewhere, such as in a reversible section or on a flow, wrap the step in a decorator. You can also wrap one decorator in another:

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

`FailureAsCase` is the decorator behind `.CraftOrElse(craft, failureAsCase)`. If you use one of these calls, a recorded run keeps each attempt of the step. A picture draws the last attempt of a step, and one ring for `AllAttempted`, which names the effect. If you pass a decorator as a step yourself, it shows up as one step.

## An outdated outcome runs the use case again

Sometimes another run is faster and changes what this run has read. The outcome then says that it is outdated, such as `Conflict`. With [Apia](https://github.com/Meerownymous/Apia), it comes from the step `CommittedBranch` of the package `Apia.Eluvion`.

The use case decides by itself that it runs again, because only it knows which outcome another attempt can change. Build the chain as always, and name the refusal with `RetriedOn` as its last call:

```csharp
// in a use case that takes the memory
seed =>
{
    var branch = memorizing.NewBranch();
    return seed
        .Craft(new WishAsTag())
        .Effect(new InBranch<Tag>(branch))
        .Craft(
            new CommittedBranch(
                branch,
                new Conflict("The post changed in the meantime.")
            )
        )
        .RetriedOn(new Any<Conflict>(), attempts: 2);
}
```

`UseCaseEnvelope` calls the function again for each attempt. A branch of Apia remembers what it has read, so after a conflict it would only find the same conflict. Open it inside the function, and each attempt gets a new one. If a wish needs two commits, make two use cases with one commit each.

| Before you use it | What it means |
| --- | --- |
| the first run counts as an attempt | If the last one is outdated too, the caller gets its outcome like any other |
| an exception ends the run | [A chain meets a failing step](#a-chain-meets-a-failing-step) says more |
| each attempt builds the chain again | Create what serves only one attempt inside the function, such as the branch above |
| each attempt runs every step again | A write before the outdated outcome happens again, so it must do no harm |
| the wish is read once | Each attempt gets the same wish. If it contains a stream, the second attempt finds the stream empty |
| it is the last call of a use case | Anywhere else, such as in the middle of a chain, the code doesn't compile |
| the outcome must be able to hold the refusal | If `Conflict` is no case of its `OneOf`, the first run throws before any step and names the cases. `Conflict<Guid>` is another case than `Conflict` |
| a picture shows each attempt | To picture the second one, let another run come first in the test |

## A run can be cancelled

You pass a `CancellationToken` to `Yield(wish, cancel)`, and every step of the chain gets it. If a step waits for something, its function takes the token as the last parameter and passes it on:

```csharp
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

After you cancel, no new step starts, and the caller gets an `OperationCanceledException`:

| Where the run is | What happens |
| --- | --- |
| in a step that uses the token | the step stops |
| in a step that ignores the token | the step runs to its end, and the chain stops after it, even if it was the last step of the use case |
| in a step that fails after the cancellation | the failure is the `InnerException` of the `OperationCanceledException` |
| in a reversible section | the reversals run without a token, so they run to their end |
| in a retry or in front of a fallback | there is no further attempt and no fallback. The failure is still the `InnerException` |

A token belongs to one run, so a step never takes it in its constructor. Nor does it travel unseen in an `AsyncLocal`, and no other value does either.

## A reversible section takes its writes back

`.Reversible(failureBucket)` opens a reversible section on a verified section. `.Effect(effect, reversal)` pairs each write with the step that takes it back. `AsReversible` builds the same section as an object, for parts of the library that take a craft. A use case writes the section directly in its chain, up to the `.Settled()` that closes it:

```csharp
.Reversible(failureBucket)
.Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
.Effect(new InOrders(orders), new RemovedOrder(orders))
.Settled()
```

If a step fails or the run is cancelled, the reversals run backwards from there, and then the caller gets the exception. If a reversal fails, its failure goes to the failure bucket, an `IEffect<ReversalFailure<T>>` that the caller passes in.

`Spread` and `Drained` aren't available inside a section, so you fan out outside of it. The writes are real while the section runs, and [ADR 0001](adr/0001-reversible-sections-instead-of-transactions.md) says why we avoid the word transaction and why the section is flat.

## A fact is asked

A fact is a statement about a value, and the chain asks it at yield. `IFact<T>` says whether the statement is true for a value, and how an error message describes it if it isn't.

`Validated<T>` is for what always holds if the code is right. It asks its facts in order and stops the run at the first one that is false. It is an effect, so the value goes on if every fact is true:

```csharp
.Craft(new OrderAsInvoice())
.Effect(
    new Validated<Invoice>(
        new AsFact<Invoice>(
            invoice => invoice.Total >= 0,
            "total not negative"
        ),
        new TotalAddsUp()
    )
)

.Effect(new Validated<int>(n => n > 0, n => n < 100))
```

You can pass a fact as a function or as an object. There is a constructor for each, so you don't need a cast. If a fact has its own class, it passes its class name as the description. A bare function gets the description `AsFact`:

```csharp
public sealed class TotalAddsUp()
    : FactEnvelope<Invoice>(
        invoice =>
            invoice.Total == invoice.Lines.Sum(line => line.Price),
        nameof(TotalAddsUp)
    );
```

If a fact is false, `Validated<T>` throws an `UnfulfilledFactException`, and its message contains the description of the fact. The name of an exception type ends in `Exception` (ELV19).

| What you check | Take |
| --- | --- |
| what always holds if the code is right, such as the total of an invoice | `Validated<T>`, which throws |
| what a person entered, such as an empty title | `.VerifiedAgainst(…)`, because [a refusal is a case](#a-refusal-is-a-case) |
| which values of a flow go on | `Matching`, which takes the same facts |

Nothing in the library reads an attribute.

## Null stops at the boundary

A chain never passes on a `null` (ELV2). Every project turns on nullable reference types, and [SNIP1016_NullLiteral](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1016_NullLiteral.md), [SNIP1023_Coalescing](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1023_Coalescing.md) and [SNIP1024_NullForgiving](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1024_NullForgiving.md) keep null, `??` and `!` out of the code.

Third-party code makes no such promise. `NoNull<T>` takes a value from outside and passes it on. If the value is missing, it throws a `NullArrivedException`:

```csharp
new NoNull<Post>(() => JsonSerializer.Deserialize<Post>(body))
    .Value()
```

If a missing value is not a failure, use `NullFallback<T>` and give it a fallback:

```csharp
new NullFallback<string>(
    () => Environment.GetEnvironmentVariable(FOLDER_VARIABLE),
    () => ""
)
```

Every value from outside goes through one of the two. This includes `FromJson`, because the serializer returns null for the JSON literal `null`. If an API wants a null from you, [Null at the border of a third-party API](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1016_NullLiteral.md#null-at-the-border-of-a-third-party-api) shows the one statement for it.

## A step is named for its result

A step is named for the result it yields or the state it leaves behind (ELV6). If you name it for an activity, readers know what the step does, but still have to find out what comes out:

| We write | We avoid | Because |
| --- | --- | --- |
| `NeedingEvaluation` | `NeedsEvaluation` | the values that still need it |
| `SanitizedHtml` | `HtmlSanitizer` | the value after cleaning |
| `WithinCreditLimit` | `OrderValidator` | the state it makes sure of |
| `ReservedStock` | `ReserveStock` | the state it leaves behind |
| `InOrderRepo` | `SaveOrder` | where the value is afterwards |
| `OrderFromRepo` | `OrderRepositoryHelper` | where the value comes from |
| `WarehouseNotification` | `NotifyWarehouse` | the thing that fires |

A name that starts with `As` is for a wrapper that turns a function or a value into an interface, such as `AsCraft`. Every other step follows these patterns:

| Pattern | Means |
| --- | --- |
| `WithX` | the value with X added |
| `XAsY` | X turned into Y |
| `InX` | the value after an effect has put it into X |
| `XFromY` | X, taken from Y |
| `Xing` or a plural | the resulting set |
| `XNotification` | a trigger |
| `Retrying`, `BackFalling` | a decorator: the step it takes, plus what happens if that step fails |

[SNIP4001_InterfaceNoun](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP4001_InterfaceNoun.md) requires a class to have the noun of its interface in its name: `CountLabel` is an `ILabel`. Classes of the interfaces in this table don't need that noun:

| Interface | A class is named for | Example |
| --- | --- | --- |
| `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow` | its result, in the patterns above | `InRepo` |
| `IFact` | what holds | `IsPayable` |
| `IUseCase` | what happens | `OrderPlacement` |
| `IExtending` | the steps it gives back | `RecordedSteps` |
| `IText`, `IScalar`, `IMap` of Tonga | what makes it special, like Tonga's own `Trimmed` | `NoNull`, an `IScalar` |

If your project has its own classes for these Tonga interfaces, add `IText, IScalar, IMap` to the line shown in [the build holds the rules](#the-build-holds-the-rules).

A class never takes the bare name of an interface or a namespace (ELV8):

| Class | Allowed? |
| --- | --- |
| `Reversible : IReversible` | no |
| `Recording : IExtending`, next to an `IRecording` | no |
| `Drained : ISeed` | yes, because it only names the intent |

A family of steps uses the same word across several interfaces:

| Family | Members |
| --- | --- |
| Link | `CraftLink`, `SeedLink` |
| Branch | `BranchAsCraft`, `BranchAsEffect` |
| Switch | `CraftSwitch`, `SeedSwitch` |
| Morph | `CraftMorph`, `TriggerMorph` |
| Crafted… | `CraftedSeed`, `CraftedFlow` |
| AsX | `AsCraft`, `AsSeed` |
| XEnvelope | `CraftEnvelope`, `FactEnvelope` |

A name that ends in -er or -or describes an activity, so Eluvion doesn't allow it. [SNIP4007_AvoidedNoun](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP4007_AvoidedNoun.md) forbids `Handler`, `Producer` and `Factory` everywhere.

If a class implements an interface of .NET, it takes the noun of that interface, even with -er: the private `ChannelObserver` in `Observed` is an `IObserver<T>`. [SNIP4005_FunctionName](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP4005_FunctionName.md) requires that a function is named for what it turns into what, such as `valueAsCrafted`.

## An object is built once

[SNIP1003_InterfaceRequired](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1003_InterfaceRequired.md) requires every class with behaviour to have an interface. For a new step, use an interface of Eluvion before you write your own (ELV10): `ISeed`, `ICraft`, `IEffect`, `ITrigger`, `IFlow`, `IReversible`, `ISection`, `IReversibleSection` or `IFact`.

A reversal is bound to its value and needs no input, so it is an `ITrigger`.

No object changes after it is built (ELV13). A step is `sealed`, keeps its constructor parameters unchanged and does its work in its one method:

```csharp
// The step counts: the second run sees the count of the first
public sealed class ReservedStock : EffectEnvelope<Order>
{
    private int reserved;
    public ReservedStock(IStockLedger ledger)
        : base(async order => { reserved++; }) { }
}

// The metrics keep the count, because state belongs there
public sealed class ReservedStock(
    IStockLedger ledger,
    IMetrics metrics
) : EffectEnvelope<Order>(async order =>
    {
        await ledger.Reserve(order.Lines);
        metrics.Increment("stock.reserved");
    });
```

The library leaves synchronization to the caller, so a step that concurrent chains share must not keep anything from a run.

A reversible section stores how far it got in the value that it passes on, and its steps don't share a ledger. That value is an `IReachedValue<T>`: the value itself, together with the way back from it.

The constructor only takes its arguments and passes them on, and the work waits for `Yield`, `Act` or `Fire`. So you only pay for allocations when you build a chain, even if it never runs:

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

A step takes four constructor arguments at most. With six, it would be a chain inside a class. A use case may take more, because it takes the arguments of all the steps in its chain.

## A smart only wraps

A smart is an extension method on an interface of Eluvion. It builds an object and returns it. It runs nothing while the chain is being built (ELV14_SmartRun):

```csharp
// Wraps: AsSeed asks the scalar at yield
public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
    new AsSeed<T>(scalar);

// Runs: the value is read while the chain is being built
public static ISeed<T> AsSeed<T>(this IScalar<T> scalar) =>
    new AsSeed<T>(scalar.Value());
```

`Craft`, `Effect` and `Trigger` only wrap too, because each of them builds a link and returns it. If you write your own smart, it follows the same rule. If it has to decide something, it uses a branch step:

```csharp
public static ISeed<Invoice> Invoiced(
    this ISeed<Order> origin
) =>
    origin.Craft(new OrderAsInvoice());
```

[SNIP1025_InstantiatingSmart](https://github.com/Meerownymous/Snippers/blob/main/docs/rules/SNIP1025_InstantiatingSmart.md) of Snippers applies to every extension method. The method returns a new object of the class with its name, or passes one to the chain. ELV14_SmartRun also applies in a project without Snippers: the smarts of a chain run nothing. The one exception is `.Yield(…)` with one answer for each case of a `OneOf` outcome, which is short for `.Answered(…).Yield()`.

## A use case holds one chain

A use case is one flat chain that contains all of its steps. Every call is on its own line and at the same level, including the calls of a section. Only parts of the library are nested, such as envelopes and bridges, never a step of the use case.

| Part of the use case | Rule |
| --- | --- |
| Chain | There is only one, from the seed of the wish to the last step. The use case starts no other |
| Constructor | It takes only what the use case needs |
| Depth | As flat as possible, with one level of branching at most (ELV30_NestedChain). A branch is a step that decides, such as `Spread` or `ConditionalCraft`, and each path is one step or a few steps in a row. If a path branches or a step needs a chain, that part becomes a step of its own in `Steps/`. You can then read the use case from top to bottom |
| Method | Use the standard ones, such as `Craft`, `Effect` and `Trigger`. A new ability comes in as an object that you pass to one of them. It only gets a method of its own if an object can't say it, as with [`RetriedOn`](#an-outdated-outcome-runs-the-use-case-again), which is about the whole chain |

The class passes a lambda to `UseCaseEnvelope<TWish, TOutcome>`, and the lambda builds the chain on the seed:

```csharp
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

If a use case needs no wish, it has only its outcome as a type argument. Its chain begins with a seed without a value, and the caller writes `Yield()`:

```csharp
public sealed class MemoryHealth(IWorld world)
    : UseCaseEnvelope<OneOf<Done, Unavailable>>(start =>
        start
            .CraftOrElse(
                new ReachedWorld(world),
                (WorldDownException _) =>
                    new Unavailable("The memory is down.")
            )
    );
```

It also fits wherever a function with a `CancellationToken` is expected. This only wraps the use case, and each call of the function builds its chain and runs it:

```csharp
Func<CancellationToken, Task<OneOf<Done, Unavailable>>> health =
    new MemoryHealth(world);
```

A controller, a consumer or a scheduler builds the use case and passes the wish to `Yield(…)`. If the wish is a record, write `Yield(new("Tea", 2))` and leave out its type. We keep this calling code thin, so it doesn't need its own test:

```csharp
app.MapGet(
    "/orders/{id}",
    async (Guid id, CancellationToken cancel) =>
        Results.Ok(
            await new OrderById(orders)
                .Yield(new(id), cancel)
        )
);
```

You can use the same steps for a request and for a queue, because the transport is an `ISeed` or an `IFlow`. A named craft turns what the calling code receives into what the use case takes, so the use case knows nothing about HTTP.

## A use case packs its data anew

A use case has at most two nested records: `Wish` for what it takes, and one for what it returns. Each has only the values that this use case needs (ELV25_ForeignRecord).

If a use case returns a stored record, its caller sees every value in it. The shape of the storage then decides the shape of the API, and neither can change alone (ELV28_StoredRecord).

| What | Where it belongs |
| --- | --- |
| a part of the wish or of the outcome | nested in the record that contains it (ELV26_ScatteredPart) |
| a refusal | from `Replycate`, or in a file of its own (ELV27_SurplusNesting) |
| a helper | in the use case, but private (ELV27_SurplusNesting) |

| Question | Answer |
| --- | --- |
| The outcome looks like the stored record today. | It is still a record of its own. |
| What about plain values and enums? | They need no record. |
| What does a decorator declare? | Nothing. It takes the use case in its constructor and has the same wish and outcome. |
| How does ELV28_StoredRecord know what is stored? | Your `.editorconfig` says it, as [its page](rules/ELV28_StoredRecord.md) shows. |

## The build holds the rules

[Eluvion.Snippers](../src/Eluvion.Snippers/README.md) is an analyzer that checks ELV1_ChainBool, ELV4_BranchedChain, ELV14_SmartRun and ELV25_ForeignRecord to ELV30_NestedChain. It comes in two packages: `Eluvion.Snippers.Harsh` fails the build, and `Eluvion.Snippers.Tolerant` warns. You don't get them by installing Eluvion: a green build would turn red, and the .NET 9 SDK ignores `ExcludeAssets="analyzers"`, so you couldn't leave them out.

If you build with Snippers, list the eight interfaces whose classes need no noun, on one line under `[*.cs]`: `snippers.interfaces_without_noun = ISeed, ICraft, IEffect, ITrigger, IFlow, IFact, IUseCase, IExtending`.

## Signals

In a review, look for these signals. Each one links to the section that tells you what to do.

| Signal | Section |
| --- | --- |
| an `if` around the chain that picks the next step | [A branch is a step](#a-branch-is-a-step) |
| a branch inside a branch, or a chain inside a step | [A use case holds one chain](#a-use-case-holds-one-chain) |
| an `if` that asks whether anything was found | [A count makes the decision](#a-count-makes-the-decision) |
| a `bool` as the value of a chain | [A count makes the decision](#a-count-makes-the-decision) |
| an effect that throws for an outcome that the domain knows | [A refusal is a case](#a-refusal-is-a-case) |
| a `try` around a `Yield(…)` | [A chain meets a failing step](#a-chain-meets-a-failing-step) |
| a `null` as a result | [Null stops at the boundary](#null-stops-at-the-boundary) |
| a name in -er or -or, or the name of an activity | [A step is named for its result](#a-step-is-named-for-its-result) |
| a craft that writes and returns its input | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| an effect that changes the value | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| one class that is two kinds of step | [A step is one of five kinds](#a-step-is-one-of-five-kinds) |
| a field that a step changes | [An object is built once](#an-object-is-built-once) |
| more than four constructor arguments | [An object is built once](#an-object-is-built-once) |
| a `CancellationToken` in the constructor of a step | [A run can be cancelled](#a-run-can-be-cancelled) |
| a smart that yields, acts or awaits | [A smart only wraps](#a-smart-only-wraps) |
