using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Conflict if the branch already has the follow, read by id so that the commit protects it.</summary>
public sealed class FollowedBefore(IBranch branch)
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>(
            async wish =>
                !new Missing<Follow>()
                    .Holds(
                        await branch.Entities<Follow>()
                            .Entity(
                                new WishedFollowIdentity()
                                    .Of(wish)
                            )
                    ),
            _ => new Conflict("You already follow this member.")
        )
    );
