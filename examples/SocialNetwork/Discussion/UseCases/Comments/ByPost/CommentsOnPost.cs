using Apia;
using Apia.Memory;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>The comments on the post wished for, oldest first.</summary>
public sealed class CommentsOnPost(IRecall discussion)
    : CraftEnvelope<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuchPost>>(async wish =>
        OneOf<IReadOnlyList<Comment>, NoSuchPost>.FromT0(
            await discussion.Entities<Comment>()
                .Matching(comment => comment.PostId == wish.PostId)
                .OrderBy(comment => comment.CommentedAt)
                .ThenBy(comment => comment.CommentId)
                .ToListAsync()
        )
    );
