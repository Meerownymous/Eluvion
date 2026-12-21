using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>The commenting on a post in the name of a member.</summary>
public sealed class PostCommenting(IBranch discussion, Func<DateTime> now)
    : UseCaseEnvelope<PostCommenting.Wish, OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(seed =>
        seed
            .Craft(
                new WishAsComment(now)
            ).VerifiedAgainst(
                new UnknownPost(discussion),
                new BlankComment()
            ).Effect(
                new InBranch<Comment>(discussion)
            ).Craft(
                new CommittedBranch<Comment, NoSuchPost, Unacceptable>(discussion)
            )
    )
{
    /// <summary>A member's wish to comment on a post.</summary>
    public sealed record Wish(Guid AuthorId, Guid PostId, string Text);
}
