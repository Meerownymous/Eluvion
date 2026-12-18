using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Posts a place, a link or a text into a timeline of the person.</summary>
public sealed class TimelinePosting(TimelinePosting.Wish wish, IBranch branch, Func<DateTime> now)
    : SeedEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        new WishedPost(wish, now)
            .VerifiedAgainst(
                new UnknownTimeline(branch, wish.TimelineId),
                new UnpostableContent(wish)
            )
            .Effect(
                new InBranch<Post>(branch)
            )
            .Craft(
                new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish to remember a place, a link or a text in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId, PostKind Kind, string Content);
}
