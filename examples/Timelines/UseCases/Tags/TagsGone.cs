using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Tags;

/// <summary>Every tag on the posts staged as deleted in the branch.</summary>
public sealed class TagsGone<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var tag in
        branch.Aggregate(
            new TagsByPostsQuery(
                valueAsPostIds(value)
            )
        )
    )
        await branch.Delete<Tag>(tag.TagId);
});
