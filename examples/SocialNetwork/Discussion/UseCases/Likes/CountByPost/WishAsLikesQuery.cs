using Apia.Query;
using Eluvion.Craft;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>Query that counts the likes of the post in the wish.</summary>
public sealed class WishAsLikesQuery() : CraftEnvelope<LikeCountByPost.Wish, IProjectionQuery<int>>(wish =>
    new LikeCountQuery(wish.PostId)
);
