using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Labels a post of the person; the same label on the same post is one tag.</summary>
public sealed class PostTagging(PostTagging.Wish wish, IBranch branch)
    : SeedEnvelope<OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(
        new WishedTag(wish)
            .VerifiedAgainst(
                new UnknownPost(branch, wish.PostId),
                new UnlabelledTag(wish)
            )
            .Effect(
                new InBranch<Tag>(branch)
            )
            .Craft(
                new CommittedBranch<Tag, NoSuchPost, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish to label one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, string Label);
}
