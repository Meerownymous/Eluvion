using Eluvion.Craft;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>The follow a wish asks for, under the id its follower and followed give it.</summary>
public sealed class WishedFollow() : CraftEnvelope<FollowCreation.Wish, Follow>(wish =>
    new Follow(
        new FollowIdFromFollowerAndFollowed()
            .Of(wish),
        wish.FollowerId,
        wish.FollowedId
    )
);
