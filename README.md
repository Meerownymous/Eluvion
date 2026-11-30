[![EO principles respected here](http://www.elegantobjects.org/badge.svg)](http://www.elegantobjects.org)

# Eluvion

Use cases as objects, for .NET.

A use case usually ends up as one long method. Eluvion breaks it into four kinds of object, chained in the order they run. You can name each one, test it alone, and reuse it in the next use case.

Built on [Tonga](https://github.com/Meerownymous/Tonga), following [Elegant Objects](http://www.elegantobjects.org). `net9.0`. No release yet, so names still move.

## What it looks like

```csharp
var post = await new SeedFromJson<CreatePostCommand>(body)
    .Effect(new Validated<CreatePostCommand>(validator))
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
| **Seed** | `() → T` | Where the flow starts |
| **Craft** | `T → T'` | Changes the value. Your actual logic lives here |
| **Effect** | `T → T` | Acts on the world, passes the value on |
| **Trigger** | `() → ()` | Fires without caring about the value |

Objects are named after their result, never after an activity. `WithAuthor` is a value that has an author. `InRepo` is the state after storing. There is no `HandlePost`, no `StorePost`, no `IsValid`.

Nothing runs while you build the chain. The work starts at `Yield()`.

## Decisions are counts, not booleans

There are no booleans in a flow and no `null`. A decision is a difference in how many values there are, and that lives in the type.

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

To pick instead of branching, `SeedSwitch` takes the first case whose fact holds.

## When it doesn't fit

A use case of three lines doesn't need this. Four objects to store one row is worse than one method. The gain starts when reading a use case means separating what belongs together from what is incidental.

Also worth knowing before you adopt it:

- Everything is `Task`-based. A synchronous domain pays for state machines it doesn't need.
- No compensation yet. If a late step throws, an earlier `Effect` has already written. The design for fixing that is in [docs/design/reversible.md](https://github.com/Meerownymous/Eluvion/blob/main/docs/design/reversible.md).
- `net9.0` only, and 0.x.

The question that decides it: should a use case be a sequence of named things, or a procedure? For the second, everything here is in the way.

## Going deeper

- [DESIGN_GUIDE.md](https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md) — the rules a step has to follow, in one page
- [USECASE_DESIGN.md](https://github.com/Meerownymous/Eluvion/blob/main/USECASE_DESIGN.md) — the long form: how to decompose a use case, with every rule traced back to Clean Code, SOLID, Clean Architecture and Elegant Objects
- [GLOSSARY.md](https://github.com/Meerownymous/Eluvion/blob/main/GLOSSARY.md) — the words this project uses and the ones it avoids

<details>
<summary>What's missing</summary>

- **No error decorators.** Tonga has `RetryOnError` and friends for `IScalar`. There's no equivalent for a flow, so a failing step propagates as-is.
- **`Cases` is only an effect.** It can't branch into a different type and carry the flow on.
- **No concurrency guards.** Objects here aren't protected against concurrent use.
- **`Nullable` is disabled** in the project file.
- **No release.** CI packs and publishes on a tag, and no tag exists.

</details>

## License

MIT. See [LICENSE](https://github.com/Meerownymous/Eluvion/blob/main/LICENSE).
