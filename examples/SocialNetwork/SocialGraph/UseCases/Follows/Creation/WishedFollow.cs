using Eluvion.Seed;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>The follow the wish asks for, under the id its follower and followed give it.</summary>
public sealed class WishedFollow(FollowCreation.Wish wish) : SeedEnvelope<Follow>(() =>
    Task.FromResult(
        new Follow(
            new FollowIdFromFollowerAndFollowed()
                .Of(wish),
            wish.FollowerId,
            wish.FollowedId
        )
    )
);
