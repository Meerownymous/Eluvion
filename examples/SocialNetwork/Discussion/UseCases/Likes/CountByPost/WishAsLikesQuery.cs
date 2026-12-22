using Apia.Query;
using Eluvion.Craft;

namespace SocialNetwork.Discussion.UseCases.Likes.CountByPost;

/// <summary>The wish as the query that counts the likes of its post.</summary>
public sealed class WishAsLikesQuery() : CraftEnvelope<LikeCountByPost.Wish, IProjectionQuery<int>>(wish =>
    new LikeCountQuery(wish.PostId)
);
