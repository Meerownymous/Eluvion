using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>AlreadyFollowed, where the branch holds the follow already; read by id, so the commit protects it.</summary>
public sealed class FollowedBefore(IBranch branch, FollowCreation.Wish wish)
    : CaseEnvelope<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        async () =>
            !new Missing<Follow>()
                .Holds(
                    await branch.Entity<Follow>(
                        new FollowIdFromFollowerAndFollowed()
                            .Of(wish)
                    )
                ),
        new AlreadyFollowed(wish.FollowedId)
    );
