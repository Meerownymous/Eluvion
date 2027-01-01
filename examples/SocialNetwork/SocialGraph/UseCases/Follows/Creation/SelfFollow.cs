using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using Tonga;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Unacceptable if members try to follow themselves.</summary>
public sealed class SelfFollow()
    : CraftEnvelope<FollowCreation.Wish, IOptional<OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>>(
        new ConditionalCraft<FollowCreation.Wish, OneOf<Follow, NoSuch<Guid>, Unacceptable, Conflict>>(
            wish => wish.FollowerId == wish.FollowedId,
            _ => new Unacceptable("Members cannot follow themselves.")
        )
    );
