using Apia.Memory;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

/// <summary>The number of followers of a member.</summary>
public sealed class FollowerCountByMember(FollowerCountByMember.Wish wish, IRecall socialGraph)
    : UseCaseEnvelope<int>(
        new Projected<int>(
            socialGraph,
            new FollowerCountQuery(wish.MemberId)
        )
    )
{
    /// <summary>A wish to see how many follow a member.</summary>
    public sealed record Wish(Guid MemberId);
}
