using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>Conflict if the branch already has the like, read by id so that the commit protects it.</summary>
public sealed class LikedBefore(IBranch branch)
    : CraftEnvelope<Like, IOptional<OneOf<Like, NoSuch<Guid>, Conflict>>>(
        new ConditionalCraft<Like, OneOf<Like, NoSuch<Guid>, Conflict>>(
            async like =>
                !new Missing<Like>()
                    .Holds(
                        await branch.Entities<Like>()
                            .Entity(like.LikeId)
                    ),
            _ => new Conflict("You already like this post.")
        )
    );
