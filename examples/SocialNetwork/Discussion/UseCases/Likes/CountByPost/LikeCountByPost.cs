using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>The number of likes of a post.</summary>
public sealed class LikeCountByPost(IRecall discussion)
    : UseCaseEnvelope<LikeCountByPost.Wish, int>(seed =>
        seed
            .Craft(
                new Projected<Wish, int>(
                    discussion,
                    wish => new LikeCountQuery(wish.PostId)
                )
            )
    )
{
    /// <summary>A wish to see how many like a post.</summary>
    public sealed record Wish(Guid PostId);
}
