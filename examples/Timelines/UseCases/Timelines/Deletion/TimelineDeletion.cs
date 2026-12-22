using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deletion of a timeline of the person, with its posts, their tags and their attachments.</summary>
public sealed class TimelineDeletion(IBranch branch)
    : UseCaseEnvelope<TimelineDeletion.Wish, OneOf<Deleted, NoSuchTimeline, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(new UnknownTimeline(branch))
            .Craft(new DeletedAsTimelinePosts(branch))
            .Effect(new DeletedTimeline(branch))
            .Effect(new DeletedPosts(branch))
            .Effect(new DeletedTags<TimelinePosts>(branch, gone => gone.PostIds))
            // The blobs are found through the attachments of the posts, so they go first.
            .Effect(new DeletedAttachmentBlobs<TimelinePosts>(branch, gone => gone.PostIds))
            .Effect(new DeletedPostAttachments<TimelinePosts>(branch, gone => gone.PostIds))
            .Craft(new TimelinePostsAsDeleted())
            .Craft(new CommittedBranch<Deleted, NoSuchTimeline>(branch))
    )
{
    /// <summary>A person's wish to forget one of their timelines with everything in it.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
