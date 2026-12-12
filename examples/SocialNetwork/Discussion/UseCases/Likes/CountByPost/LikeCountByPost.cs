using Apia.Memory;
using Apia.Steps;
using Eluvion.Seed;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>Counts the likes of a post.</summary>
public sealed class LikeCountByPost(LikeCountByPost.Wish wish, IRecall discussion)
    : SeedEnvelope<int>(
        new Projected<int>(
            discussion,
            new LikeCountByPostQuery(wish.PostId)
        )
    )
{
    /// <summary>A wish to see how many like a post.</summary>
    public sealed record Wish(Guid PostId);
}
