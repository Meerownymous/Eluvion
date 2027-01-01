using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>NoSuch if the branch doesn't have the post being commented on, read by id so that the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CraftEnvelope<Comment, IOptional<OneOf<Comment, NoSuch<Guid>, Unacceptable, Stale>>>(
        new ConditionalCraft<Comment, OneOf<Comment, NoSuch<Guid>, Unacceptable, Stale>>(
            async comment =>
                new Missing<Post>()
                    .Holds(
                        await branch.Entities<Post>()
                            .Entity(comment.PostId)
                    ),
            comment => new NoSuch<Guid>(comment.PostId)
        )
    );
