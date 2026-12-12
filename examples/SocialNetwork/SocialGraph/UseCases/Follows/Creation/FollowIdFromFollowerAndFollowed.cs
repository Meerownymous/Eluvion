using Apia.Identity;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>The identity of a follow, one for each follower and followed, in that order.</summary>
public sealed class FollowIdFromFollowerAndFollowed() : IdentityEnvelope<FollowCreation.Wish>(wish =>
    new BytesIdentity()
        .Of([..wish.FollowerId.ToByteArray(), ..wish.FollowedId.ToByteArray()])
);
