using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>Posts a text of a member.</summary>
public sealed class PostCreation(PostCreation.Wish wish, IBranch discussion, Func<DateTime> now)
    : SeedEnvelope<OneOf<Post, Unacceptable, Stale>>(
        new WishedPost(wish, now)
            .VerifiedAgainst(
                new BlankPost(wish)
            )
            .Effect(
                new InBranch<Post>(discussion)
            )
            .Craft(
                new CommittedBranch<Post, Unacceptable>(discussion)
            )
    )
{
    /// <summary>A member's wish to post a text.</summary>
    public sealed record Wish(Guid AuthorId, string Text);
}
