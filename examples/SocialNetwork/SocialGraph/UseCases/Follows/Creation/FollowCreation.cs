using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Lets a member follow another one; one member follows another once.</summary>
public sealed class FollowCreation(FollowCreation.Wish wish, IBranch socialGraph)
    : SeedEnvelope<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        new AsSeed<Wish>(wish)
            .VerifiedAgainst(
                new UnknownMember(socialGraph),
                new SelfFollow(),
                new FollowedBefore(socialGraph)
            )
            .Craft(
                new WishedFollow()
            )
            .Effect(
                new InBranch<Follow>(socialGraph)
            )
            // A member stays once registered, so a stale commit met the same follow from elsewhere.
            .Craft(
                new Committed<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>(
                    socialGraph,
                    new AlreadyFollowed(wish.FollowedId)
                )
            )
    )
{
    /// <summary>A member's wish to follow another one.</summary>
    public sealed record Wish(Guid FollowerId, Guid FollowedId);
}
