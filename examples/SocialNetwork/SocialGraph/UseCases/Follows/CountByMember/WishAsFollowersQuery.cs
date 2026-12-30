using Apia.Query;
using Eluvion.Craft;

namespace SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

/// <summary>Query that counts the followers of the member in the wish.</summary>
public sealed class WishAsFollowersQuery() : CraftEnvelope<FollowerCountByMember.Wish, IProjectionQuery<int>>(wish =>
    new FollowerCountQuery(wish.MemberId)
);
