using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>Lets a member like a post; one member likes a post once.</summary>
public sealed class PostLiking(PostLiking.Wish wish, IBranch discussion)
    : SeedEnvelope<OneOf<Like, NoSuchPost, AlreadyLiked>>(
        new WishedLike(wish)
            .VerifiedAgainst(
                new UnknownPost(discussion, wish.PostId),
                new LikedBefore(discussion, wish)
            )
            .Effect(
                new InBranch<Like>(discussion)
            )
            // A post stays as it was posted, so a stale commit met the same like from elsewhere.
            .Craft(
                new Committed<Like, NoSuchPost, AlreadyLiked>(
                    discussion,
                    new AlreadyLiked(wish.PostId)
                )
            )
    )
{
    /// <summary>A member's wish to like a post.</summary>
    public sealed record Wish(Guid MemberId, Guid PostId);
}
