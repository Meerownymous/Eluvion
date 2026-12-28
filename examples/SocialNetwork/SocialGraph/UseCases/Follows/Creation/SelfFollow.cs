using Eluvion.Craft;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Unacceptable, where the member wishes to follow themselves.</summary>
public sealed class SelfFollow()
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
            wish => wish.FollowerId == wish.FollowedId,
            _ => new Unacceptable("Members cannot follow themselves.")
        )
    );
