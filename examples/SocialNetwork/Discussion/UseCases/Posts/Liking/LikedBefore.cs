using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>AlreadyLiked, where the branch holds the like, read by id for the commit to protect it.</summary>
public sealed class LikedBefore(IBranch branch)
    : CraftEnvelope<Like, IOptional<OneOf<Like, NoSuchPost, AlreadyLiked>>>(
        new ConditionalCraft<Like, OneOf<Like, NoSuchPost, AlreadyLiked>>(
            async like =>
                !new Missing<Like>()
                    .Holds(
                        await branch.Entities<Like>()
                            .Entity(like.LikeId)
                    ),
            like => new AlreadyLiked(like.PostId)
        )
    );
