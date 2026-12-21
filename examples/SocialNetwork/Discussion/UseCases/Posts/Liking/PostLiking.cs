using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>The liking of a post by a member; one member likes a post once.</summary>
public sealed class PostLiking(IBranch discussion)
    : UseCaseEnvelope<PostLiking.Wish, OneOf<Like, NoSuchPost, AlreadyLiked>>(seed =>
        seed
            .Craft(new WishAsLike())
            .VerifiedAgainst(
                new UnknownPost(discussion),
                new LikedBefore(discussion)
            ).Effect(
                new InBranch<Like>(discussion)
            )
            // A post stays as it was posted, so a stale commit met the same like from elsewhere.
            .CraftOrElse(
                new Committed<Like>(discussion),
                new AlreadyLiked()
            )
    )
{
    /// <summary>A member's wish to like a post.</summary>
    public sealed record Wish(Guid MemberId, Guid PostId);
}
