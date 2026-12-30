using Eluvion.Craft;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>Like that the wish asks for, with an id made from its member and post.</summary>
public sealed class WishAsLike() : CraftEnvelope<PostLiking.Wish, Like>(wish =>
    new Like(
        new WishedLikeIdentity()
            .Of(wish),
        wish.MemberId,
        wish.PostId
    )
);
