using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>The number of likes of a post.</summary>
public sealed class LikeCountByPost(IRecall discussion)
    : UseCaseEnvelope<LikeCountByPost.Wish, int>(seed =>
        seed
            .Craft(new WishAsLikesQuery())
            .Craft(
                new Projected<int>(discussion)
            )
    )
{
    /// <summary>A wish to see how many like a post.</summary>
    public sealed record Wish(Guid PostId);
}
