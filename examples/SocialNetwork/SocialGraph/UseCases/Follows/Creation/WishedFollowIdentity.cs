using Apia.Identity;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Identity of a follow, unique for each follower and followed member, in that order.</summary>
public sealed class WishedFollowIdentity() : IdentityEnvelope<FollowCreation.Wish>(
    new AsIdentity<FollowCreation.Wish>(wish =>
        new BytesIdentity()
            .Of([..wish.FollowerId.ToByteArray(), ..wish.FollowedId.ToByteArray()])
    )
);
