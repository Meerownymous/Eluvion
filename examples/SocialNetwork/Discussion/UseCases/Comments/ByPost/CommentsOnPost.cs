using Apia;
using Apia.Memory;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>Comments on the post that the wish names, oldest first.</summary>
public sealed class CommentsOnPost(IRecall discussion)
    : CraftEnvelope<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuch<Guid>>>(async wish =>
        OneOf<IReadOnlyList<Comment>, NoSuch<Guid>>.FromT0(
            await discussion.Entities<Comment>()
                .Matching(comment => comment.PostId == wish.PostId)
                .OrderBy(comment => comment.CommentedAt)
                .ThenBy(comment => comment.CommentId)
                .ToListAsync()
        )
    );
