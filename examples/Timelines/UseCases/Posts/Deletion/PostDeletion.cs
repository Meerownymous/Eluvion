using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The deletion of a post of the person, with its tags and its attachments.</summary>
public sealed class PostDeletion(IBranch branch)
    : UseCaseEnvelope<PostDeletion.Wish, OneOf<Deleted, NoSuchPost, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(new UnknownPost(branch))
            .Effect(new DeletedPost(branch))
            .Effect(new DeletedTags<Deleted>(branch, gone => [gone.Id]))
            // The blobs are found through the post's attachments, so they go first.
            .Effect(new DeletedAttachmentBlobs<Deleted>(branch, gone => [gone.Id]))
            .Effect(new DeletedPostAttachments<Deleted>(branch, gone => [gone.Id]))
            .Craft(new CommittedBranch<Deleted, NoSuchPost>(branch))
    )
{
    /// <summary>A person's wish to forget one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
