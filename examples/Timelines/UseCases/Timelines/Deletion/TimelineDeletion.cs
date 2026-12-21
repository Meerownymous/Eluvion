using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deletion of a timeline of the person, with its posts, their tags and their photos.</summary>
public sealed class TimelineDeletion(IBranch branch)
    : UseCaseEnvelope<TimelineDeletion.Wish, OneOf<Deleted, NoSuchTimeline, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(
                new UnknownTimeline(branch)
            ).Craft(
                new DeletedAsTimelinePosts(branch)
            ).Effect(
                new TimelineGone(branch)
            ).Effect(
                new PostsGone(branch)
            ).Effect(
                new TimelineTagsGone(branch)
            )
            // The pictures are found through the photos of the posts, so they go first.
            .Effect(
                new TimelinePhotosGone(branch)
            ).Effect(
                new TimelinePostPhotosGone(branch)
            ).Craft(new TimelinePostsAsDeleted())
            .Craft(
                new CommittedBranch<Deleted, NoSuchTimeline>(branch)
            )
    )
{
    /// <summary>A person's wish to forget one of their timelines with everything in it.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
