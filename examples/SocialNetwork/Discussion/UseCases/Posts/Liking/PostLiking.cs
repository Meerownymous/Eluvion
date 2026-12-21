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
            ).Craft(
                new CommittedLike(discussion)
            )
    )
{
    /// <summary>A member's wish to like a post.</summary>
    public sealed record Wish(Guid MemberId, Guid PostId);
}
