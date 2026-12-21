using Apia.Memory;
using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;
using Apia.Steps;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByOwnerTag;

/// <summary>The posts the owner tagged with the label, across all their timelines, newest first.</summary>
public sealed class PostsByOwnerTag(PostsByOwnerTag.Wish wish, IRecall recall)
    : UseCaseEnvelope<IReadOnlyList<PostAndLabels>>(
        new Answers<PostAndLabels>(
            recall,
            new PostsAndLabelsQuery(
                new OwnerTaggedPostsQuery(wish.OwnerId, wish.Label)
            )
        ).Drained()
            .Craft(new Listed<PostAndLabels>())
    )
{
    /// <summary>A person's wish to find all their posts carrying a label, wherever they put them.</summary>
    public sealed record Wish(Guid OwnerId, string Label);
}
