using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>NoSuchPost if the branch doesn't have the post being liked, read by id so that the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CraftEnvelope<Like, IOptional<OneOf<Like, NoSuchPost, AlreadyLiked>>>(
        new ConditionalCraft<Like, OneOf<Like, NoSuchPost, AlreadyLiked>>(
            async like =>
                new Missing<Post>()
                    .Holds(
                        await branch.Entities<Post>()
                            .Entity(like.PostId)
                    ),
            like => new NoSuchPost(like.PostId)
        )
    );
