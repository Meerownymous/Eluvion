using Eluvion.Craft;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Follow that the wish asks for, with an id made from the follower and the followed member.</summary>
public sealed class WishAsFollow() : CraftEnvelope<FollowCreation.Wish, Follow>(wish =>
    new Follow(
        new WishedFollowIdentity()
            .Of(wish),
        wish.FollowerId,
        wish.FollowedId
    )
);
