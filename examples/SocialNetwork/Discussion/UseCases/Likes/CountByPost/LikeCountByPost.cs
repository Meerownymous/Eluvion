using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>Number of likes of a post.</summary>
public sealed class LikeCountByPost(IRecall discussion)
    : UseCaseEnvelope<LikeCountByPost.Wish, int>(seed =>
        seed
            .Craft(new WishAsLikesQuery())
            .Craft(new Projected<int>(discussion))
    )
{
    /// <summary>Wish to see how many members like a post.</summary>
    public sealed record Wish(Guid PostId);
}
