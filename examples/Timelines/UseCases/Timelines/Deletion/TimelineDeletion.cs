using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Tags;
using Tonga;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Use case that deletes a person's timeline, with its posts and their tags and attachments.</summary>
public sealed class TimelineDeletion(IBranch branch)
    : UseCaseEnvelope<TimelineDeletion.Wish, OneOf<Deleted, NoSuchTimeline, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(new UnknownTimeline(branch))
            .Craft(new DeletedAsTimelinePosts(branch))
            .Effect(new DeletedTimeline(branch))
            .Effect(new DeletedPosts(branch))
            .Effect(new DeletedTags<TimelinePosts>(branch, gone => gone.PostIds))
            .Effect(new DeletedAttachments<TimelinePosts>(branch, gone => gone.PostIds))
            .Craft(new TimelinePostsAsDeleted())
            .Craft(new CommittedBranch<Deleted, NoSuchTimeline>(branch))
    )
{
    /// <summary>Wish of a person to delete one of their timelines with everything in it.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
