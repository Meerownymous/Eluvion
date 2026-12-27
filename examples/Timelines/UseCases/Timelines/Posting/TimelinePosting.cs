using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>The posting of a place, a link or a text into a timeline of the person, with its attachments in order.</summary>
public sealed class TimelinePosting(
    IBranch branch, Func<DateTime> now, params IReadOnlyList<IBlob<string>> attachments
)
    : UseCaseEnvelope<TimelinePosting.Wish, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(seed =>
        seed
            .Craft(new WishAsPost(now))
            .VerifiedAgainst(new UnknownTimeline(branch), new UnpostableContent(attachments))
            .Effect(new InBranch<Post>(branch))
            .Effect(new AttachmentsInBranch(branch, attachments))
            .Craft(new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch))
    )
{
    /// <summary>A person's wish to remember a place, a link or a text in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId, PostKind Kind, string Content);
}
