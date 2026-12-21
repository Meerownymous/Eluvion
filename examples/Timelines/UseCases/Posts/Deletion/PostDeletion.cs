using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The deletion of a post of the person, with its tags and its photos.</summary>
public sealed class PostDeletion(PostDeletion.Wish wish, IBranch branch)
    : UseCaseEnvelope<OneOf<Deleted, NoSuchPost, Stale>>(
        wish.AsSeed()
            .Craft(new WishAsDeleted())
            .VerifiedAgainst(
                new UnknownPost(branch, wish.PostId)
            ).Effect(
                new PostGone(branch)
            ).Effect(
                new TagsGone(branch)
            )
            // The pictures are found through the post's photos, so they go first.
            .Effect(
                new PhotosGone(branch)
            ).Effect(
                new PostPhotosGone(branch)
            ).Craft(
                new CommittedBranch<Deleted, NoSuchPost>(branch)
            )
    )
{
    /// <summary>A person's wish to forget one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
