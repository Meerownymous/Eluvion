using Eluvion.Seed;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>The like the wish asks for, under the id its member and post give it.</summary>
public sealed class WishedLike(PostLiking.Wish wish) : SeedEnvelope<Like>(() =>
    Task.FromResult(
        new Like(
            new LikeIdFromMemberAndPost()
                .Of(wish),
            wish.MemberId,
            wish.PostId
        )
    )
);
