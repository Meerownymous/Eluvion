using Apia.Identity;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>The identity of a like, one for each member and post.</summary>
public sealed class LikeIdFromMemberAndPost() : IdentityEnvelope<PostLiking.Wish>(wish =>
    new BytesIdentity()
        .Of([..wish.MemberId.ToByteArray(), ..wish.PostId.ToByteArray()])
);
