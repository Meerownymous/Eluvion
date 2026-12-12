# Examples

## Timelines

The Timelines example of [Apia](https://github.com/Meerownymous/Apia), a storage abstraction for .NET, with its
use cases written as Eluvion chains: a person keeps timelines of places, links, texts and photos, and tags the posts in
them.

- `Apia/` holds Apia's memory interfaces, copied without any backend: `IMemory`, `IRecall`, `IEntities`, `IBranches`,
  `IBranch`, the queries, blobs and identities, and the smarts that read through them. Nothing here keeps an entity.
- `Timelines/` holds the entities and queries as Apia's example has them, and the ten use cases rewritten. Each use
  case is an `ISeed` of its outcome, built from the wish and the memory it reads or writes, and the design rules
  fail its build as they fail the library's.
- `Timelines.Tests/` runs the use cases against `StandInMemory`, a memory kept in the process for the tests alone.

A writing use case reads the same way throughout:

```csharp
new WishedPost(wish, now)                                        // the post the wish asks for
    .VerifiedAgainst(
        new UnknownTimeline(branch, wish.TimelineId),            // read by id, so the commit protects it
        new UnpostableContent(wish)
    )
    .Effect(new InBranch<Post>(branch))                          // staged
    .Craft(new CommittedChanges<Post, NoSuchTimeline, Unacceptable>(branch))
```

The use case's `SeedEnvelope` is handed that section and settles it: the outcome is the refusal that answers, or
what came of the commit.

The branch is handed to the steps that read and write through it, so a value in the chain is the entity alone and a
record never holds a branch. The caller opens one branch per run — `memory.Branches().Branch()` — because a branch
commits once. Each refusal is an object of its own beside the use case, named after the situation it answers, and they are
asked in the order Apia's version asked its requirements.

Apia's own version scoped every use case to the person who wished it, through a `ScopedMemory`. Scoping is a
backend's work and lies outside the interfaces copied here, so the wishes still carry the owner but nothing narrows
the memory by it.
