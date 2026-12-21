using Apia.Memory;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>The comments on a post, oldest first.</summary>
public sealed class CommentsByPost(IRecall discussion)
    : UseCaseEnvelope<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuchPost>>(seed =>
        seed
            .VerifiedAgainst(
                new UnknownPost(discussion)
            ).Craft(
                new CommentsOnPost(discussion)
            )
    )
{
    /// <summary>A wish to read the comments on a post.</summary>
    public sealed record Wish(Guid PostId);
}
