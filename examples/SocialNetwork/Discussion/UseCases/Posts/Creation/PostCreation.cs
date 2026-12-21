using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>The creation of a post with the text of a member.</summary>
public sealed class PostCreation(PostCreation.Wish wish, IBranch discussion, Func<DateTime> now)
    : UseCaseEnvelope<OneOf<Post, Unacceptable, Stale>>(
        wish.AsSeed()
            .Craft(
                new WishAsPost(now)
            ).VerifiedAgainst(
                new BlankPost(wish)
            ).Effect(
                new InBranch<Post>(discussion)
            ).Craft(
                new CommittedBranch<Post, Unacceptable>(discussion)
            )
    )
{
    /// <summary>A member's wish to post a text.</summary>
    public sealed record Wish(Guid AuthorId, string Text);
}
