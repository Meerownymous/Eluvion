using Apia.Memory;
using Eluvion.Craft;
using Eluvion.Seed;
using Timelines.Memory;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByOwnerAndTag;

/// <summary>Lists the posts of the person that carry a label across all their timelines, newest first.</summary>
public sealed class PostsByOwnerAndTag(PostsByOwnerAndTag.Wish wish, IRecall recall)
    : SeedEnvelope<IReadOnlyList<PostAndLabels>>(
        new Answers<PostAndLabels>(
            recall,
            new PostsAndLabelsQuery(
                new PostsByOwnerAndTagQuery(wish.OwnerId, wish.Label)
            )
        )
            .Drained()
            .Craft(new Listed<PostAndLabels>())
    )
{
    /// <summary>A person's wish to find all their posts carrying a label, wherever they put them.</summary>
    public sealed record Wish(Guid OwnerId, string Label);
}
