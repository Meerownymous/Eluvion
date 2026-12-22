using Apia;
using Apia.Memory;
using Eluvion.Seed;
using SocialNetwork.SocialGraph.UseCases.Follows;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>The id of every member whom the member follows.</summary>
public sealed class FollowedIds(IRecall recall, Guid memberId) : SeedEnvelope<IReadOnlyCollection<Guid>>(async () =>
    await recall.Entities<Follow>()
        .Matching(follow => follow.FollowerId == memberId)
        .Select(follow => follow.FollowedId)
        .ToListAsync()
);
