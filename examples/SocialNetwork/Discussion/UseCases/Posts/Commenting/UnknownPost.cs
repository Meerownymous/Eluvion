using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>NoSuchPost if the branch doesn't have the post being commented on, read by id so that the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CraftEnvelope<Comment, IOptional<OneOf<Comment, NoSuchPost, Unacceptable, Stale>>>(
        new ConditionalCraft<Comment, OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(
            async comment =>
                new Missing<Post>()
                    .Holds(
                        await branch.Entities<Post>()
                            .Entity(comment.PostId)
                    ),
            comment => new NoSuchPost(comment.PostId)
        )
    );
