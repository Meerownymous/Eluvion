using Apia.Query;
using Eluvion.Craft;

namespace SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

/// <summary>The wish as the query that counts the followers of its member.</summary>
public sealed class WishAsFollowersQuery() : CraftEnvelope<FollowerCountByMember.Wish, IProjectionQuery<int>>(wish =>
    new FollowerCountQuery(wish.MemberId)
);
