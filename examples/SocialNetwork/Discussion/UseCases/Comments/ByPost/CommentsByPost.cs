using Apia.Memory;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Posts;
using Tonga;
using Eluvion.Refusal;

namespace SocialNetwork.Discussion.UseCases.Comments.ByPost;

/// <summary>Comments on a post, oldest first.</summary>
public sealed class CommentsByPost(IRecall discussion)
    : UseCaseEnvelope<CommentsByPost.Wish, OneOf<IReadOnlyList<Comment>, NoSuch<Guid>>>(seed =>
        seed
            .VerifiedAgainst(new UnknownPost(discussion))
            .Craft(new CommentsOnPost(discussion))
    )
{
    /// <summary>Wish to read the comments on a post.</summary>
    public sealed record Wish(Guid PostId);
}
