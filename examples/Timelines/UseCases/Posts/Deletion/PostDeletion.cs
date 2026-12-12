using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Deletes a post of the person together with its tags and its photo.</summary>
public sealed class PostDeletion(PostDeletion.Wish wish, IBranch branch)
    : SeedEnvelope<OneOf<Deleted, NoSuchPost, Stale>>(
        new Deleted(wish.PostId)
            .AsSeed()
            .VerifiedAgainst(
                new UnknownPost(branch, wish.PostId)
            )
            .Effect(
                new PostGone(branch)
            )
            .Craft(
                new CommittedBranch<Deleted, NoSuchPost>(branch)
            )
    )
{
    /// <summary>A person's wish to forget one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
