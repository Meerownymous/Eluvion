using Apia;
using Apia.Memory;
using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>The comments on the post that was found, oldest first.</summary>
public sealed class CommentsOnPost(IRecall discussion, Guid postId)
    : CraftEnvelope<OneOf<Post, NotFound>, OneOf<IReadOnlyList<Comment>, NoSuchPost>>(async _ =>
        OneOf<IReadOnlyList<Comment>, NoSuchPost>.FromT0(
            await discussion.Entities<Comment>()
                .Matching(comment => comment.PostId == postId)
                .OrderBy(comment => comment.CommentedAt)
                .ThenBy(comment => comment.CommentId)
                .ToListAsync()
        )
    );
