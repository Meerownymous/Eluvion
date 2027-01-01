using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Refusal;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>Use case that adds a member's comment to a post.</summary>
public sealed class PostCommenting(IBranch discussion, Func<DateTime> now)
    : UseCaseEnvelope<PostCommenting.Wish, OneOf<Comment, NoSuch<Guid>, Unacceptable, Stale>>(seed =>
        seed
            .Craft(new WishAsComment(now))
            .VerifiedAgainst(new UnknownPost(discussion), new BlankComment())
            .Effect(new InBranch<Comment>(discussion))
            .Craft(new CommittedBranch<Comment, NoSuch<Guid>, Unacceptable>(discussion))
    )
{
    /// <summary>Wish of a member to comment on a post.</summary>
    public sealed record Wish(Guid AuthorId, Guid PostId, string Text);
}
