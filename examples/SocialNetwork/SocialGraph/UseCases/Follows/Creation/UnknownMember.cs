using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>NoSuchMember, where the branch holds no member the wish would follow, read by id for the commit to protect it.</summary>
public sealed class UnknownMember(IBranch branch)
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
            async wish =>
                new Missing<Member>()
                    .Holds(
                        await branch.Entities<Member>()
                            .Entity(wish.FollowedId)
                    ),
            wish => new NoSuchMember(wish.FollowedId)
        )
    );
