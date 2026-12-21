using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;

namespace SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

/// <summary>The number of followers of a member.</summary>
public sealed class FollowerCountByMember(IRecall socialGraph)
    : UseCaseEnvelope<FollowerCountByMember.Wish, int>(seed =>
        seed
            .Craft(
                new Projected<Wish, int>(
                    socialGraph,
                    wish => new FollowerCountQuery(wish.MemberId)
                )
            )
    )
{
    /// <summary>A wish to see how many follow a member.</summary>
    public sealed record Wish(Guid MemberId);
}
