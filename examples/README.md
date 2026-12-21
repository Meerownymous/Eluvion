# Examples

`Orders/` is the shop the README follows: it keeps stock and orders behind two interfaces of its own, and its tests
in `Orders.Tests/` picture every outcome of its use cases. The other examples port Apia's own.

## Timelines

The Timelines example of [Apia](https://github.com/Meerownymous/Apia), a storage abstraction for .NET, with its
use cases written as Eluvion chains: a person keeps timelines of places, links, texts and photos, and tags the posts in
them.

- `Apia/` holds Apia's memory interfaces, copied without any backend: `IMemory`, `IRecall`, `IEntities`, `IMemorizing`,
  `IBranch`, `IScopes`, `IScope`, the queries and their warps, blobs and identities, and the smarts that read through
  them. Nothing here keeps an entity.
- `Timelines/` holds the entities and queries as Apia's example has them, and the ten use cases rewritten. Each use
  case is an `ISeed` of its outcome, built from the wish and the memory it reads or writes. A breach of `ELV1`, `ELV4`,
  `ELV14` or a rule of [Strictify](https://github.com/Meerownymous/Strictify) fails its build.
- `Apia.Steps/` holds the Eluvion steps both examples share over Apia's memory: `RecalledEntity`, `Missing`,
  `InBranch`, `CommittedBranch`, `Committed`, `Answers`, `Projected`, `Listed`.
- `Timelines.Tests/` runs the use cases against `StandInMemory` from `Apia.StandIn/`, a memory kept in the process
  for the tests alone. A test plants what it starts from with Apia's seeding, copied into `Apia.StandIn/Seeding`:
  a `Seed` of an entity with what belongs to it, and a `Scenario` of several, as in
  `new Seed<Timeline>(travel, new BelongingPost("Coast", new BelongingTags("sea"))).Plant(memory)`.

A writing use case reads the same way throughout:

```csharp
new WishedPost(wish, now)                                        // the post the wish asks for
    .VerifiedAgainst(
        new UnknownTimeline(branch, wish.TimelineId),            // read by id, so the commit protects it
        new UnpostableContent(wish)
    )
    .Effect(new InBranch<Post>(branch))                          // staged
    .Craft(new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch))
```

The use case's `SeedEnvelope` is handed that section and settles it: the outcome is the refusal that answers, or
what came of the commit.

The branch is handed to the steps that read and write through it, so a value in the chain is the entity alone and a
record never holds a branch. The caller opens one branch per run — `memory.Memorizing().NewBranch()` — because a branch
commits once. Each refusal is an object of its own beside the use case, named after the situation it answers, and they are
asked in the order Apia's version asked its requirements.

Apia's own version scoped every use case to the person who wished it, through `memory.Scoped(scopes)`. The stand-in
memory narrows what it reads and changes by such scopes as well. The use cases here take their memory unscoped, so the
wishes still carry the owner but nothing narrows the memory by it.

A photo post holds any number of photos, each a blob under an id of its own. A `PostPhoto` under the same id names
the post and the photo's position there:

```csharp
await branch.Save<IBlob<Photo>>(                  // the picture
    new AsBlob<Photo>(
        new Photo(photoId, picture.Details()),
        new PictureContent(picture)
    )
);
await branch.Save(                                // where it belongs
    new PostPhoto(photoId, post.PostId, position)
);
```

`PhotoByPost` finds the `PostPhoto` by post and position, then reads the blob under its id. A deletion removes the
`PostPhoto` and the blob of each photo. We want a post's photos found by a condition, and Apia's `Matching` throws for
a blob.

## SocialNetwork

The SocialNetwork example of Apia, with its nine use cases written the same way: members register under a username,
follow one another, post, comment and like, and read a feed of whom they follow.

- `SocialNetwork/` holds the entities, outcomes and queries as Apia's example has them, and the use cases rewritten.
- `SocialNetwork.Tests/` runs them against `StandInMemory`.

Where a stale commit means that another run took what this one read as free — the same like, the same follow, the
same username — the use case answers that refusal instead of `Stale`, as Apia's version does:

```csharp
new WishedLike(wish)
    .VerifiedAgainst(new UnknownPost(discussion, wish.PostId), new LikedBefore(discussion, wish))
    .Effect(new InBranch<Like>(discussion))
    .CraftOrElse(new Committed<Like>(discussion), new AlreadyLiked(wish.PostId))
```

Apia's version gives each bounded context — discussion, membership, social graph — a scope over one memory, which
lets it write its own entities and read the others'. Here each use case is handed the branch or recall of the context
it belongs to, by name, unscoped. The races Apia's tests run against its backends are left
out, because the stand-in memory commits one run at a time; a stale commit is played by `StaleAnsweringMemorizing`.
