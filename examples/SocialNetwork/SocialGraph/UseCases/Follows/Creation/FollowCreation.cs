using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Use case that lets a member follow another one, but only once.</summary>
public sealed class FollowCreation(IBranch socialGraph)
    : UseCaseEnvelope<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(seed =>
        seed
            .VerifiedAgainst(new UnknownMember(socialGraph), new SelfFollow(), new FollowedBefore(socialGraph))
            .Craft(new WishAsFollow())
            .Effect(new InBranch<Follow>(socialGraph))
            .CraftOrElse(new Committed<Follow>(socialGraph), follow => new AlreadyFollowed(follow.FollowedId))
    )
{
    /// <summary>Wish of a member to follow another one.</summary>
    public sealed record Wish(Guid FollowerId, Guid FollowedId);
}
