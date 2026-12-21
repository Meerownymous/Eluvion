# Examples

`Orders/` is the shop the README follows. It keeps stock and orders behind two interfaces of its own. Its tests in
`Orders.Tests/` picture every outcome of its use cases. The other examples port Apia's own.

## Timelines

The Timelines example of [Apia](https://github.com/Meerownymous/Apia), a storage abstraction for .NET, has its use
cases written here as Eluvion chains. A person keeps timelines of places, links, texts and photos, and tags the posts
in them.

| Folder | What it holds |
| --- | --- |
| `Apia/` | Apia's memory interfaces without any backend: `IMemory`, `IRecall`, `IEntities`, `IMemorizing`, `IBranch`, `IScopes`, `IScope`, the queries and their warps, blobs and identities, and the smarts that read through them. Nothing here keeps an entity. |
| `Timelines/` | The entities and queries of Apia's example, and its ten use cases rewritten. Each use case holds one chain to its outcome: the wish comes in by `Yield(…)`, and the constructor takes the memory it reads or writes. |
| `Apia.Steps/` | The Eluvion steps both examples share over Apia's memory: `Missing`, `InBranch`, `CommittedBranch`, `Committed`, `Answers`, `Projected`. |
| `Timelines.Tests/` | The tests, which run the use cases against `StandInMemory` from `Apia.StandIn/`, a memory kept in the process. |

A breach of `ELV1`, `ELV4`, `ELV14` or a rule of [Strictify](https://github.com/Meerownymous/Strictify) fails the
build. A test plants what it starts from with Apia's seeding, copied into `Apia.StandIn/Seeding`. It plants a `Seed`
of an entity with what belongs to it, or a `Scenario` of several:
`new Seed<Timeline>(travel, new BelongingPost("Coast", new BelongingTags("sea"))).Plant(memory)`.

A writing use case reads the same way throughout:

```csharp
seed
    .Craft(
        // the post the wish asks for
        new WishAsPost(now)
    ).VerifiedAgainst(
        // read by id, so the commit protects it
        new UnknownTimeline(branch),
        new UnpostableContent()
    ).Effect(
        // staged
        new InBranch<Post>(branch)
    ).Craft(
        new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch)
    )
```

The use case's `UseCaseEnvelope` hands that chain the seed of the wish and settles the section. The outcome is the
refusal that answers, or what came of the commit. Each refusal is an object of its own beside the use case, named for
the situation it answers, and asks the post the wish became.
The refusals are asked in the order of the requirements of Apia's version.

```csharp
// one branch for each run, for a branch commits once
var branch = memory.Memorizing().NewBranch();
```

The caller opens the branch and hands it to the steps that read and write through it. A value in the chain is then
the entity alone, and a record never holds a branch.

A photo post holds any number of photos, each a blob under an id of its own. A `PostPhoto` under the same id names
the post and the photo's position there:

```csharp
// the picture
await branch.Save<IBlob<Photo>>(
    new AsBlob<Photo>(
        new Photo(photoId, picture.Details()),
        new PictureContent(picture)
    )
);
// where it belongs
await branch.Save(
    new PostPhoto(photoId, post.PostId, position)
);
```

`PhotoByPost` finds the `PostPhoto` by post and position, then reads the blob under its id. A deletion removes the
`PostPhoto` and the blob of each photo. We want a post's photos found by a condition, and Apia's `Matching` throws for
a blob.

## SocialNetwork

The SocialNetwork example of Apia has its nine use cases written the same way. Members register under a username,
follow one another, post, comment and like, and read a feed of whom they follow.

| Folder | What it holds |
| --- | --- |
| `SocialNetwork/` | The entities, outcomes and queries of Apia's example, and its use cases rewritten. |
| `SocialNetwork.Tests/` | The tests, which run the use cases against `StandInMemory`. |

A stale commit means that another run took what this run read as free: the same like, the same follow, the same
username. The use case then answers with that refusal, as Apia's version does:

```csharp
seed
    .Craft(new WishAsLike())
    .VerifiedAgainst(
        new UnknownPost(discussion),
        new LikedBefore(discussion)
    ).Effect(
        new InBranch<Like>(discussion)
    ).Craft(
        new CommittedLike(discussion)
    )
```

`CommittedLike` answers `AlreadyLiked` of the post the like is of. `CraftOrElse(craft, answer)` takes a fixed answer,
and the answer here depends on the value, which a use case no longer holds when it is built.

Apia's tests run races against its backends, and these tests leave them out. The stand-in memory commits one run at
a time, so `StaleAnsweringMemorizing` plays a stale commit.

## The use cases take their memory unscoped

Apia's version narrows the memory of a use case by scopes. The use cases here are handed their memory by name, and
nothing narrows it. The stand-in memory narrows by scopes as well.

| Example | Apia's version | Here |
| --- | --- | --- |
| Timelines | Every use case is scoped to the person who wished it, through `memory.Scoped(scopes)`. | The wishes still carry the owner. |
| SocialNetwork | Each bounded context, such as discussion, membership and the social graph, has a scope over one memory. It writes its own entities and reads the others'. | Each use case is handed the branch or recall of its context. |
