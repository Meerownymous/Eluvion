using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;
using Tonga;
using Eluvion.Refusal;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>Use case that lets a member like a post, but only once.</summary>
public sealed class PostLiking(IBranch discussion)
    : UseCaseEnvelope<PostLiking.Wish, OneOf<Like, NoSuch<Guid>, Conflict>>(seed =>
        seed
            .Craft(new WishAsLike())
            .VerifiedAgainst(new UnknownPost(discussion), new LikedBefore(discussion))
            .Effect(new InBranch<Like>(discussion))
            .CraftOrElse(new Committed<Like>(discussion), (_, _) => new Conflict("You already like this post."))
    )
{
    /// <summary>Wish of a member to like a post.</summary>
    public sealed record Wish(Guid MemberId, Guid PostId);
}
