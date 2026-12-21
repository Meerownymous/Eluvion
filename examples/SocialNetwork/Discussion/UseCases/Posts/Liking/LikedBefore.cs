using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>AlreadyLiked, where the branch holds the like; read by id, so the commit protects it.</summary>
public sealed class LikedBefore(IBranch branch)
    : CaseEnvelope<Like, OneOf<Like, NoSuchPost, AlreadyLiked>>(
        async like =>
            !new Missing<Like>()
                .Holds(
                    await branch.Entities<Like>()
                        .Entity(like.LikeId)
                ),
        like => new AlreadyLiked(like.PostId)
    );
