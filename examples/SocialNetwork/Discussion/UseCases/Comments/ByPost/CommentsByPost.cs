using Apia.Memory;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>The comments on a post, oldest first.</summary>
public sealed class CommentsByPost(CommentsByPost.Wish wish, IRecall discussion)
    : UseCaseEnvelope<OneOf<IReadOnlyList<Comment>, NoSuchPost>>(
        new RecalledEntity<Post>(discussion, wish.PostId)
            .VerifiedAgainst(
                new UnknownPost(wish.PostId)
            ).Craft(
                new CommentsOnPost(discussion, wish.PostId)
            )
    )
{
    /// <summary>A wish to read the comments on a post.</summary>
    public sealed record Wish(Guid PostId);
}
