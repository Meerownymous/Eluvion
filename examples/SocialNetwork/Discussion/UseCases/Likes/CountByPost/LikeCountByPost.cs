using Apia.Memory;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>The number of likes of a post.</summary>
public sealed class LikeCountByPost(LikeCountByPost.Wish wish, IRecall discussion)
    : UseCaseEnvelope<int>(
        new Projected<int>(
            discussion,
            new LikeCountQuery(wish.PostId)
        )
    )
{
    /// <summary>A wish to see how many like a post.</summary>
    public sealed record Wish(Guid PostId);
}
