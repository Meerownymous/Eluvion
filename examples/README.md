# Examples

`Orders/` is the shop the README follows. It keeps stock and orders behind two interfaces of its own. Its tests in
`Orders.Tests/` picture every outcome of its use cases. The other examples port Apia's own.

## Timelines

The Timelines example of [Apia](https://github.com/Meerownymous/Apia), a storage abstraction for .NET, has its use
cases written here as Eluvion chains. A person keeps timelines of places, links and texts, adds attachments to any
post in them, and tags the posts.

| Folder | What it holds |
| --- | --- |
| `Apia/` | Apia's memory interfaces without any backend: `IMemory`, `IRecall`, `IEntities`, `IMemorizing`, `IBranch`, `IScopes`, `IScope`, the queries and their warps, blobs and identities, and the smarts that read through them. Nothing here keeps an entity. |
| `Timelines/` | The use cases of Apia's example rewritten, but for `TimelineReposting`, with the entities and queries they need. Each use case holds one chain to its outcome: the wish comes in by `Yield(…)`, and the constructor takes the memory it reads or writes. |
| `Apia.Steps/` | The Eluvion steps both examples share over Apia's memory: `Missing`, `InBranch`, `CommittedBranch`, `Committed`, `Answers`, `Projected`, `Listed`, `DeletedEntities`. |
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
        new UnpostableContent(attachments)
    ).Effect(
        // staged
        new InBranch<Post>(branch)
    ).Effect(
        // staged under the post, each at its position
        new AttachmentsInBranch(branch, attachments)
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

A post of any kind may have attachments. The use case takes them behind the clock, and a post without them names none:

```csharp
new TimelinePosting(branch, now)
new TimelinePosting(branch, now, sunset, itinerary)
```

An attachment says itself what kind it is. Raw data in a media type of `image/` becomes a `Photo`, and all else, a video
too, a `File`:

```csharp
public enum AttachmentKind { Photo, File }

// the details of the raw data, which is an IBlob<Attachment>
public sealed record Attachment(
    Guid AttachmentId,
    AttachmentKind Kind,
    string MediaType
);

// the post it belongs to, and where
public sealed record PostAttachment(
    Guid AttachmentId,
    Guid PostId,
    int Position
);
```

`AttachmentByPost` finds the `PostAttachment` by post and position, then reads the blob under its id. A deletion removes
the `PostAttachment` and the blob of each attachment. We want a post's attachments found by a condition, and Apia's
`Matching` throws for a blob.

Apia's version differs here:

| | Apia's version | Here |
| --- | --- | --- |
| Posting | An image and a video each have a posting of their own, and a post with one is a text. | One posting takes attachments for a place, a link and a text. |
| Media types | It refuses all but a few types of images and videos. | It takes every type. |
| Where an attachment belongs | The post lists the ids of its images and videos, and posts can share one. | A `PostAttachment` names the post and the position, and each attachment has one post. |
| Reading one | It gives the first image or video of a post. | It gives the attachment at a position. |

## SocialNetwork

The SocialNetwork example of Apia has its nine use cases written the same way. Members register under a username,
follow one another, post, comment and like, and read a feed of whom they follow.

| Folder | What it holds |
| --- | --- |
| `SocialNetwork/` | The entities, outcomes and queries of Apia's example, and its use cases rewritten. |
| `SocialNetwork.Tests/` | The tests, which run the use cases against `StandInMemory`. |

A stale commit means that another run took what this run read as free: the same like, the same follow, the same
username. The use case then answers with that refusal, made from the like it took, as Apia's version does:

```csharp
seed
    .Craft(new WishAsLike())
    .VerifiedAgainst(
        new UnknownPost(discussion),
        new LikedBefore(discussion)
    ).Effect(new InBranch<Like>(discussion))
    .CraftOrElse(
        new Committed<Like>(discussion),
        like => new AlreadyLiked(like.PostId)
    )
```

Apia's tests run races against its backends, and these tests leave them out. The stand-in memory commits one run at
a time, so `StaleAnsweringMemorizing` plays a stale commit.

## The use cases take their memory unscoped

Apia's version narrows the memory of a use case by scopes. The use cases here are handed their memory by name, and
nothing narrows it. The stand-in memory narrows by scopes as well.

| Example | Apia's version | Here |
| --- | --- | --- |
| Timelines | Every use case is scoped to the person who wished it, through `memory.Scoped(scopes)`. | The wishes still carry the owner. |
| SocialNetwork | Each bounded context, such as discussion, membership and the social graph, has a scope over one memory. It writes its own entities and reads the others'. | Each use case is handed the branch or recall of its context. |
