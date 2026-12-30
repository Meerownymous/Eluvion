using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>Use case that creates a post with a member's text.</summary>
public sealed class PostCreation(IBranch discussion, Func<DateTime> now)
    : UseCaseEnvelope<PostCreation.Wish, OneOf<Post, Unacceptable, Stale>>(seed =>
        seed
            .Craft(new WishAsPost(now))
            .VerifiedAgainst(new BlankPost())
            .Effect(new InBranch<Post>(discussion))
            .Craft(new CommittedBranch<Post, Unacceptable>(discussion))
    )
{
    /// <summary>Wish of a member to post a text.</summary>
    public sealed record Wish(Guid AuthorId, string Text);
}
