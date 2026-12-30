using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>AlreadyFollowed if the branch already has the follow, read by id so that the commit protects it.</summary>
public sealed class FollowedBefore(IBranch branch)
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
            async wish =>
                !new Missing<Follow>()
                    .Holds(
                        await branch.Entities<Follow>()
                            .Entity(
                                new WishedFollowIdentity()
                                    .Of(wish)
                            )
                    ),
            wish => new AlreadyFollowed(wish.FollowedId)
        )
    );
