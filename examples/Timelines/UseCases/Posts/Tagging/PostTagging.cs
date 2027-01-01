using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Refusal;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Tags;
using Tonga;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Use case that tags a person's post with a label, where repeating a label on the same post adds no second tag.</summary>
public sealed class PostTagging(IMemorizing memory)
    : UseCaseEnvelope<PostTagging.Wish, OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(seed =>
    {
        var branch = memory.NewBranch();
        return seed
            .Craft(new WishAsTag())
            .VerifiedAgainst(new UnknownPost(branch), new UnlabelledTag())
            .Effect(new InBranch<Tag>(branch))
            .Craft(new CommittedBranch<Tag, NoSuchPost, Unacceptable>(branch));
    })
{
    /// <summary>Wish of a person to label one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, string Label);
}
