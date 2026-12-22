using Apia;
using Apia.Memory;
using Eluvion.Craft;
using SocialNetwork.SocialGraph.UseCases.Follows;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>The id of every member whom the member of the wish follows.</summary>
public sealed class FollowedIds(IRecall recall) : CraftEnvelope<FeedByMember.Wish, IReadOnlyCollection<Guid>>(async wish =>
    await recall.Entities<Follow>()
        .Matching(follow => follow.FollowerId == wish.MemberId)
        .Select(follow => follow.FollowedId)
        .ToListAsync()
);
