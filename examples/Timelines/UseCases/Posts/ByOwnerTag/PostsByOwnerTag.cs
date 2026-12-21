using Apia.Memory;
using Apia.Steps;
using Eluvion.UseCase;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByOwnerTag;

/// <summary>The posts the owner tagged with the label, across all their timelines, newest first.</summary>
public sealed class PostsByOwnerTag(IRecall recall)
    : UseCaseEnvelope<PostsByOwnerTag.Wish, IReadOnlyList<PostAndLabels>>(seed =>
        seed
            .Craft(
                new Answers<Wish, PostAndLabels>(
                    recall,
                    wish =>
                        new PostsAndLabelsQuery(
                            new OwnerTaggedPostsQuery(wish.OwnerId, wish.Label)
                        )
                )
            )
    )
{
    /// <summary>A person's wish to find all their posts carrying a label, wherever they put them.</summary>
    public sealed record Wish(Guid OwnerId, string Label);
}
