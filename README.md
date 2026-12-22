[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)

# Eluvion

Use cases as objects, for .NET.

A use case usually ends up as one long method. Eluvion breaks it into four kinds of object, chained in the order they run. You can name each one, test it alone, and reuse it in the next use case.

Built on [Tonga](https://github.com/Meerownymous/Tonga), following [Elegant Objects](http://www.elegantobjects.org). `net10.0`. [Version 0.2.0](https://www.nuget.org/packages/Eluvion/0.2.0) on NuGet targets .NET 9, and this page describes the next one. Names still move before 1.0.

## What it looks like

```csharp
var post = await new FromJson<CreatePostCommand>(body)
    .Effect(new Validated<CreatePostCommand>(titleGiven, titleWithinLimit))
    .Craft(new WithAuthor(userId, userRepo))
    .Craft(new AsPost())
    .Effect(new InRepo<Post>(postRepo))
    .Effect(new InSearchIndex(searchIndex))
    .Trigger(new Published<PostCreated>(eventBus))
    .Yield();
```

Read it top to bottom: what comes in, what changes it, what is stored, what is announced, what comes out. No branch, no early return, no framework deciding the order.

<details>
<summary>The same thing as a handler method</summary>

```csharp
public async Task<Post> CreatePost(string body, string userId)
{
    var command = JsonSerializer.Deserialize<CreatePostCommand>(body);
    if (!validator.Validate(command).IsValid)
        throw new ValidationException();
    var author = await userRepo.Find(userId) ?? throw new NotFoundException();
    var post = new Post(command.Text, author);
    await postRepo.Save(post);
    await searchIndex.Add(post);
    await eventBus.Publish(new PostCreated(post.Id));
    return post;
}
```

Everything here is reachable only through `CreatePost`. Storing a post and indexing it are two capabilities the next use case will write again, and testing the validation means constructing four repositories.

</details>

## The four primitives

| | Shape | What it is |
|---|---|---|
| **Seed** | `() → T` | Where the chain starts |
| **Craft** | `T → T'` | Changes the value. Your actual logic lives here |
| **Effect** | `T → T` | Acts on the world, passes the value on |
| **Trigger** | `() → ()` | Fires without caring about the value |

Objects are named after their result, never after an activity. `WithAuthor` is a value that has an author. `InRepo` is the state after storing. There is no `HandlePost` and no `StorePost`.

Nothing runs while you build the chain. The work starts at `Yield()`.

## Decisions are counts, not booleans

A chain carries objects, never a yes or no, and never `null`. A decision is a difference in how many values there are, and that lives in the type.

| Type | Values |
|---|---|
| `ISeed<T>` | exactly one |
| `IFlow<T>` | 0..n, and the chain runs once per value |
| `IOptional<T>` | 0..1 |

Crossing between them is a named step — `Spread`, `Drained`, `FirstOf`, `LastOf` — never an implicit unwrap.

```csharp
await userId.AsSeed()
    .Craft(new RecentPosts(postRepo))    // ISeed<IEnumerable<Post>>
    .Spread()                            // IFlow<Post>, one run per post
    .Effect(new InSearchIndex(index))
    .Drained()                           // back to one value
    .Yield();
```

To narrow a flow to the objects a fact holds for, `Matching` is that step:

```csharp
await userId.AsSeed()
    .Craft(new RecentPosts(postRepo))
    .Spread()
    .Matching(new DeletableBy(user))     // nought or one per post
    .Effect(new Deleted(repo))
    .Drained()
    .Yield();
```

It is a select, so the count carries the decision: where the fact holds for nothing, the flow
is empty and nothing runs. The fact is the same `IFact` that `Validated` asks, and it travels
as a function just as well.

Where the count itself decides what happens, `AtLeast` takes the bound and both reactions:

```csharp
await userId.AsSeed()
    .Craft(new RecentPosts(postRepo))
    .Spread()
    .Effect(new InSearchIndex(index))
    .Drained()
    .AtLeast(1,
        onMet: new Stored(repo),
        onShort: new NothingFound(log))
    .Yield();
```

It is an effect, so the values travel on unchanged. An empty or short result is a normal
outcome: breaking the run is one reaction the caller may pick for it, not a decision the
library makes.

To pick instead of branching, `SeedSwitch` takes the first case whose condition holds.
To go two ways on the same value, a branch step takes the condition and both paths, so
the compiler asks for the one you left off:

```csharp
await post.AsSeed()
    .Branch(() => user.Id == post.AuthorId,
        onTrue: new Deleted(repo),
        onFalse: new Refused(log))
    .Yield();
```

There is one branch per primitive: `EffectBranch` picks a reaction and the value
travels on unchanged, `CraftBranch` picks between two crafts that deliver the same
type, `TriggerBranch` picks between two triggers. `.Branch(…)` takes either pair
wherever a step chains, and two crafts carry the chain on to the crafted type. A branch
is two-way; more cases than two are `SeedSwitch`.

Where a wish may be refused, `.VerifiedAgainst(…)` names the refusals that may answer, wherever
the chain stands — at its start or after any craft. That opens a section, an `ISection`: the steps after it
run only where no refusal answers, and `Settled()` finishes it with the outcome — the refusal's,
or what the steps made. A seed envelope handed the section finishes it itself. A refusal is an object of its own — a case, the outcome where its condition
holds and nothing where it does not. A craft case sees the value the section is opened on; a seed
case asks the wish or the memory it was built with:

```csharp
await new WishedPost(wish, now)
    .VerifiedAgainst(new UnknownTimeline(branch, timelineId), new UnpostableContent(wish))
    .Effect(new InBranch<Post>(branch))
    .Craft(new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch))
    .Settled()
    .Yield();

public sealed class UnknownTimeline(IBranch branch, Guid timelineId)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        async () => new Missing<Timeline>().Holds(await branch.Entity<Timeline>(timelineId)),
        new NoSuchTimeline(timelineId));
```

A craft case may take its time as well, so it can ask the memory about the value it sees. The wish
then travels the chain as its seed, and the refusals need nothing of it handed in:

```csharp
await new AsSeed<FollowCreation.Wish>(wish)
    .VerifiedAgainst(new UnknownMember(socialGraph), new SelfFollow(), new FollowedBefore(socialGraph))
    .Craft(new WishedFollow())
    .Effect(new InBranch<Follow>(socialGraph))
    .CraftOrElse(new Committed<Follow>(socialGraph), new AlreadyFollowed(wish.FollowedId))
    .Yield(
        follow => Results.Created($"/follows/{follow.FollowId}", follow),
        missing => Results.NotFound(missing),
        refused => Results.BadRequest(refused.Reason),
        alreadyFollowed => Results.Conflict(alreadyFollowed)
    );

public sealed class UnknownMember(IBranch branch)
    : CaseEnvelope<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        async wish => new Missing<Member>().Holds(await branch.Entity<Member>(wish.FollowedId)),
        wish => new NoSuchMember(wish.FollowedId));
```

Where the outcome is a `OneOf`, `.Answered(…)` takes one answer for each of its cases: it settles the
section and answers the outcome by the function that matches it, as a step of the chain, so the
chain is a seed of the answer. `.Yield(…)` with the same answers is that and the yield at once, so
the edge — a route, a consumer — turns every outcome into its own reply in one call. A seed of a
`OneOf` takes both the same way.

A step of the section that can turn out otherwise on its own — a commit that another run beat — makes
its value or its other case. `.CraftOrElse(craft, answer)` passes the value on and answers the other
case by the given answer, in its case of the outcome; the outcome's other cases come from the
section and are not named again.

It is written flat, as a reversible section is between `.Reversible(…)` and `.Settled()`, and a
section whose steps never reach the outcome is no seed, so it does not compile. Underneath is
`CraftSwitch`, which takes cases and an `otherwise` craft where a choice is a real switch rather
than a guard. [examples/](examples/README.md) is built from it.

That is a rule about what the chain carries, not a ban on the language. Inside one step's own method an `if` or a `bool` is ordinary C# — a comparison handed to a step is how that step learns which way to go.

## Taking a section back

A chain that writes through several effects leaves the earlier writes standing when a later step throws. Put those steps in a section and hand each one the effect that takes it back:

```csharp
await orderId.AsSeed()
    .Craft(new OrderFromRepo(orders))
    .Craft(new AsReversible<Order>(new ReversalFailureLogged(log))
        .Effect(new ReservedStock(ledger), new ReleasedStock(ledger))
        .Effect(new ChargedPayment(psp), new RefundedPayment(psp))
        .Craft(new AsApproved(approver))
        .Effect(new InOrderRepo(orders), new WithdrawnOrder(orders))
        .Settled())
    .Trigger(new Published<OrderApproved>(bus, approved))
    .Yield();
```

If `InOrderRepo` throws, the reversals run backwards from the break — `WithdrawnOrder`, `RefundedPayment`, `ReleasedStock` — and the original exception carries on outwards with its type intact. A step given no reversal stays where it is, and `Kept<T>` says so where that matters. A reversal that throws is reported to the failure effect, and the unwind keeps going.

A finished section is an `ICraft`, so it drops into a flow too and scopes per value there.

A short section can be written flat on the chain instead, with no bracket around it. These are the same steps as above, and they do the same:

```csharp
await orderId.AsSeed()
    .Craft(new OrderFromRepo(orders))
    .Reversible(new ReversalFailureLogged(log))
    .Effect(new ReservedStock(ledger), new ReleasedStock(ledger))
    .Effect(new ChargedPayment(psp), new RefundedPayment(psp))
    .Craft(new AsApproved(approver))
    .Effect(new InOrderRepo(orders), new WithdrawnOrder(orders))
    .Settled()
    .Trigger(new Published<OrderApproved>(bus, approved))
    .Yield();
```

There `Settled()` hands back an `ISeed`, so the chain carries on where the section ended, and the trigger stays outside it. The nesting is indentation and nothing else, which a formatter can take away, so a long or nested section is better written as the object above.

[ADR 0001](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0001-reversible-sections-instead-of-transactions.md) says why this is not called a transaction.

## Watching a run

Wrap a seed in `Watched` and every step that wears an envelope hands the watch what it did:
what a craft took and yielded, what an effect acted on, that a trigger fired, every value a flow
spawned, what a step threw. The chain itself stays as it was written.

```csharp
var passages = new List<Passage>();
await new Watched<Post>(postCreation, new AsEffect<Passage>(passages.Add)).Yield();
```

## Pictures of a use case

`eluvion-pictures` draws every use case of an app twice: as a disc, the seed in the middle and a ring for every step, and as a depth table that shows how deep a `Yield` dives and what every step does on the way back up. The rings come from the chain in the use case's class, the words from the doc comments of its steps, and the runs from the app's own tests.

A use case is a class that hands its chain to `SeedEnvelope`. A test that runs it under a `Pictured` names one run the pictures show; a test without one adds nothing to them. `Pictured` watches the code from its making until it is disposed, so the test itself stays as it was: the run is the first use case that ends in that stretch.

```csharp
[Fact]
public async Task RefusesAPostWithoutTitle()
{
    using var picture = new Pictured("Post without a title");
    Assert.NotNull(await Record.ExceptionAsync(() => new PostCreation(body, users, posts).Yield()));
}
```

```bash
dotnet eluvion-pictures --app src/Blog --tests tests/Blog.Tests --out pictures
```

The command comes with the `Eluvion.Pictures.Tool` package (`dotnet tool install Eluvion.Pictures.Tool`); inside this repository, `dotnet run --project src/Eluvion.Pictures.Tool --` runs it. It runs the tests, then writes `<UseCase>.shapes.html`, `<UseCase>.depth.html` and an `index.html` into `pictures`. `--passages <folder>` draws from passages already recorded and skips the tests. `examples/Blog` is a small app that shows it all.

## When it doesn't fit

A use case of three lines doesn't need this. Four objects to store one row is worse than one method. The gain starts when reading a use case means separating what belongs together from what is incidental.

Also worth knowing before you adopt it:

- Everything is `Task`-based. A synchronous domain pays for state machines it doesn't need.
- A reversible section compensates, it is not atomic. The writes are real while it runs, and a reversal can fail. It also can't wrap a fan-out: `Spread` and `Drained` don't exist inside a section.
- `net10.0` only, and 0.x.

The question that decides it: should a use case be a sequence of named things, or a procedure? For the second, everything here is in the way.

## Going deeper

- [DESIGN_GUIDE.md](DESIGN_GUIDE.md) — the rules a step has to follow, in one page
- [USECASE_DESIGN.md](USECASE_DESIGN.md) — the long form: how to decompose a use case, with every rule traced back to Clean Code, SOLID, Clean Architecture and Elegant Objects
- [GLOSSARY.md](GLOSSARY.md) — the words this project uses and the ones it avoids

<details>
<summary>What's missing</summary>

- **No error decorators.** Tonga has `RetryOnError` and friends for `IScalar`. There's no equivalent for a chain, so a failing step propagates as-is.
- **`Cases` is only an effect.** It can't branch into a different type and carry the chain on.
- **No concurrency guards.** Objects here aren't protected against concurrent use.

</details>

## License

MIT. See [LICENSE](LICENSE).
