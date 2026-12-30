using Apia.Memory;
using Apia.Steps;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.UseCase;
using Timelines.UseCases.Posts.SharedQueries;
using Tonga;

namespace Timelines.UseCases.Posts.ByOwnerTag;

/// <summary>Posts that the owner tagged with a label, across all their timelines, newest first.</summary>
public sealed class PostsByOwnerTag(IRecall recall)
    : UseCaseEnvelope<PostsByOwnerTag.Wish, IReadOnlyList<PostAndLabels>>(seed =>
        seed
            .Craft(new WishAsPostsQuery())
            .Craft(new Answers<PostAndLabels>(recall))
            .Spread()
            .Drained()
            .Craft(new Listed<PostAndLabels>())
    )
{
    /// <summary>Wish of a person to find all their posts with a label, in any timeline.</summary>
    public sealed record Wish(Guid OwnerId, string Label);
}
