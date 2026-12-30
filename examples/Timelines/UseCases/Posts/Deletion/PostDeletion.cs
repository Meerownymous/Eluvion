using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Tags;
using Tonga;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Use case that deletes a person's post, with its tags and attachments.</summary>
public sealed class PostDeletion(IBranch branch)
    : UseCaseEnvelope<PostDeletion.Wish, OneOf<Deleted, NoSuchPost, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(new UnknownPost(branch))
            .Effect(new DeletedPost(branch))
            .Effect(new DeletedTags<Deleted>(branch, gone => [gone.Id]))
            .Effect(new DeletedAttachments<Deleted>(branch, gone => [gone.Id]))
            .Craft(new CommittedBranch<Deleted, NoSuchPost>(branch))
    )
{
    /// <summary>Wish of a person to delete one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
