using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

/// <summary>Number of followers of a member.</summary>
public sealed class FollowerCountByMember(IRecall socialGraph)
    : UseCaseEnvelope<FollowerCountByMember.Wish, int>(seed =>
        seed
            .Craft(new WishAsFollowersQuery())
            .Craft(new Projected<int>(socialGraph))
    )
{
    /// <summary>Wish to see how many members follow a member.</summary>
    public sealed record Wish(Guid MemberId);
}
