# Examples

`Orders/` is the shop from the README. It has its own two interfaces for stock and orders, and its tests in
`Orders.Tests/` draw a picture of every outcome of its use cases. The other examples are ported from Apia,
except for `Reminders/`. That is the program from the README of `Eluvion.Pushkin`, which sends a push to a phone.

## Timelines

[Apia](https://github.com/Meerownymous/Apia) is a storage abstraction for .NET, and Timelines is one of its examples.
Here, we wrote its use cases as Eluvion chains. A person collects places, links and texts in timelines. They can add
attachments to each post, and tag it.

| Folder | What it holds |
| --- | --- |
| `Apia/` | Apia's memory interfaces without any backend: `IMemory`, `IRecall`, `IEntities`, `IMemorizing`, `IBranch`, `IScopes`, `IScope`, the queries and their warps, blobs and identities, and the smarts that read through them. Nothing in this folder stores an entity. |
| `Timelines/` | The rewritten use cases of Apia's example, except `TimelineReposting`, with the entities and queries they need. Each use case is one chain that ends in its outcome. You pass the wish to `Yield(…)`, and the constructor takes the memory that the use case reads or writes. |
| `Apia.Steps/` | The Eluvion steps for Apia's memory that both examples share: `Missing`, `InBranch`, `CommittedBranch`, `Committed`, `Answers`, `Projected`, `Listed`, `DeletedEntities`. |
| `Timelines.Tests/` | The tests. They run the use cases against `StandInMemory` from `Apia.StandIn/`, which keeps everything in the memory of the process. |

If the code breaks `ELV1_ChainBool`, `ELV4_BranchedChain`, `ELV14_SmartRun` or a rule of [Snippers](https://github.com/Meerownymous/Snippers), the
build fails. Each test creates its starting data with Apia's plantable entities, copied into
`Apia.StandIn/Planting`. It plants a `PlantableEntity`, which is an entity with everything that belongs to it, or a
`Scenario` with several of them:
`new PlantableEntity<Timeline>(travel, new BelongingPost("Coast", new BelongingTags("sea"))).Plant(memory)`.

All use cases that write look like this:

```csharp
seed
    .Craft(
        // the post that the wish asks for
        new WishAsPost(now)
    ).VerifiedAgainst(
        // read by id, so the commit protects what we read
        new UnknownTimeline(branch),
        new UnpostableContent(attachments)
    ).Effect(
        // staged for the commit
        new InBranch<Post>(branch)
    ).Effect(
        // staged for the post, each with its position
        new AttachmentsInBranch(branch, attachments)
    ).Craft(
        new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch)
    )
```

The `UseCaseEnvelope` of the use case gives that chain the seed of the wish and settles the section. The outcome is
the first refusal that applies, or the result of the commit. Each refusal is its own object next to the use case
and is named for the situation it handles. The refusals check the post that we made from the wish, in the same order as
the requirements in Apia's version.

```csharp
// one branch for each run, because a branch only commits once
var branch = memory.Memorizing().NewBranch();
```

The caller opens the branch and passes it to the steps that read and write through it. So the value in the chain is
only the entity, and a record never contains a branch.

`PostTagging` takes the memory instead and opens the branch itself, once for each run. So you can run it again with
`RetryingWhen` if its commit is stale:

```csharp
await new PostTagging(memory.Memorizing())
    .RetryingWhen(
        outcome => outcome is { Value: Stale },
        attempts: 2
    ).Yield(wish)
```

A post of any kind can have attachments. You pass them to the use case after the clock, or leave them out:

```csharp
new TimelinePosting(branch, now)
new TimelinePosting(branch, now, sunset, itinerary)
```

An attachment knows what kind it is. If the media type of the raw data starts with `image/`, it becomes a `Photo`.
Everything else becomes a `File`, even a video:

```csharp
public enum AttachmentKind { Photo, File }

// describes the raw data, which is an IBlob<Attachment>
public sealed record Attachment(
    Guid AttachmentId,
    AttachmentKind Kind,
    string MediaType
);

// the post it belongs to, and its position there
public sealed record PostAttachment(
    Guid AttachmentId,
    Guid PostId,
    int Position
);
```

`AttachmentByPost` finds the `PostAttachment` by post and position, then reads the blob with its id. If you delete a
post, the `PostAttachment` and the blob of each attachment are deleted too. We need the `PostAttachment` to find the
attachments of a post by a condition, because Apia's `Matching` throws for a blob.

Apia's version is different in these points:

| | Apia's version | Here |
| --- | --- | --- |
| Posting | There is a separate posting for images and one for videos, and a post with an image or a video is a text. | There is one posting for a place, a link or a text, and it takes attachments for all of them. |
| Media types | Only a few types of images and videos are accepted. | Every type is accepted. |
| Where an attachment belongs | The post lists the ids of its images and videos, and posts can share one. | A `PostAttachment` contains the post and the position, and each attachment belongs to one post. |
| Reading one | You get the first image or video of a post. | You get the attachment at a position. |

## SocialNetwork

We rewrote the nine use cases of Apia's SocialNetwork example in the same way. Members register with a username,
follow each other, post, comment and like, and read a feed of the people they follow.

| Folder | What it holds |
| --- | --- |
| `SocialNetwork/` | The entities, outcomes and queries of Apia's example, and its rewritten use cases. |
| `SocialNetwork.Tests/` | The tests. They run the use cases against `StandInMemory`. |

If a commit is stale, another run was faster. It took what this run still saw as free: the same like, the same follow
or the same username. The use case then answers `Conflict`, with the same reason as if it had seen the change itself:

```csharp
seed
    .Craft(new WishAsLike())
    .VerifiedAgainst(
        new UnknownPost(discussion),
        new LikedBefore(discussion)
    ).Effect(new InBranch<Like>(discussion))
    .CraftOrElse(
        new Committed<Like>(discussion),
        (_, _) => new Conflict("You already like this post.")
    )
```

Apia's tests let several runs race against its backends. We left those tests out, because the stand-in memory commits
one run at a time. Instead, `StaleAnsweringMemorizing` simulates a stale commit, and
`OvertakenMemorizing` one that is only stale in the first run.

## The use cases take their memory unscoped

In Apia's version, scopes limit what a use case sees of the memory. Here, each use case gets its memory as a
parameter, and nothing limits it. The stand-in memory could do it, because it supports scopes too.

| Example | Apia's version | Here |
| --- | --- | --- |
| Timelines | Every use case is scoped to the person who made the wish, with `memory.Scoped(scopes)`. | The wishes still contain the owner. |
| SocialNetwork | Each bounded context, such as discussion, membership and the social graph, has its own scope over one memory. It writes its own entities and reads those of the others. | Each use case gets the branch or recall of its context. |
