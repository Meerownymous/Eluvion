using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The deletion of a post of the person, with its tags and its photos.</summary>
public sealed class PostDeletion(IBranch branch)
    : UseCaseEnvelope<PostDeletion.Wish, OneOf<Deleted, NoSuchPost, Stale>>(seed =>
        seed
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(new UnknownPost(branch))
            .Effect(new DeletedPost(branch))
            .Effect(new DeletedTags<Deleted>(branch, gone => [gone.Id]))
            // The pictures are found through the post's photos, so they go first.
            .Effect(new DeletedPictures<Deleted>(branch, gone => [gone.Id]))
            .Effect(new DeletedPostPhotos<Deleted>(branch, gone => [gone.Id]))
            .Craft(new CommittedBranch<Deleted, NoSuchPost>(branch))
    )
{
    /// <summary>A person's wish to forget one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
