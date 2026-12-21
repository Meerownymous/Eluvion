using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>AlreadyLiked, where the branch holds the member's like of the post; read by id, so the commit protects it.</summary>
public sealed class LikedBefore(IBranch branch, PostLiking.Wish wish)
    : CaseEnvelope<OneOf<Like, NoSuchPost, AlreadyLiked>>(
        async () =>
            !new Missing<Like>()
                .Holds(
                    await branch.Entities<Like>()
                        .Entity(
                            new WishedLikeIdentity()
                                .Of(wish)
                        )
                ),
        new AlreadyLiked(wish.PostId)
    );
