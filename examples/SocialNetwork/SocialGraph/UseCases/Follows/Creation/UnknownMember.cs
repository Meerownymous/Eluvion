using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>NoSuch if the branch doesn't have the member to follow, read by id so that the commit protects it.</summary>
public sealed class UnknownMember(IBranch branch)
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>(
            async wish =>
                new Missing<Member>()
                    .Holds(
                        await branch.Entities<Member>()
                            .Entity(wish.FollowedId)
                    ),
            wish => new NoSuch<Guid>(wish.FollowedId)
        )
    );
