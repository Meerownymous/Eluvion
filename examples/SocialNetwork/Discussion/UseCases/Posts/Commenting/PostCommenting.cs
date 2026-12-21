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
public sealed class PostCommenting(PostCommenting.Wish wish, IBranch discussion, Func<DateTime> now)
    : UseCaseEnvelope<OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(
        wish.AsSeed()
            .Craft(
                new WishAsComment(now)
            ).VerifiedAgainst(
                new UnknownPost(discussion, wish.PostId),
                new BlankComment(wish)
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
