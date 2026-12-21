using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deletion of a timeline of the person, with its posts, their tags and their photos.</summary>
public sealed class TimelineDeletion(TimelineDeletion.Wish wish, IBranch branch)
    : SeedEnvelope<OneOf<Deleted, NoSuchTimeline, Stale>>(
        new Deleted(wish.TimelineId)
            .AsSeed()
            .VerifiedAgainst(
                new UnknownTimeline(branch, wish.TimelineId)
            ).Effect(
                new TimelineGone(branch)
            ).Craft(
                new CommittedBranch<Deleted, NoSuchTimeline>(branch)
            )
    )
{
    /// <summary>A person's wish to forget one of their timelines with everything in it.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
