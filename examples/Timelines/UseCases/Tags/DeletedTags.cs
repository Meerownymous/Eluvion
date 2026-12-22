using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Tags;

/// <summary>Every tag on the posts staged as deleted in the branch.</summary>
public sealed class DeletedTags<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(
    new DeletedEntities<TValue, Tag>(
        branch,
        value =>
            branch.Aggregate(
                new TagsByPostsQuery(
                    valueAsPostIds(value)
                )
            ).Select(tag => tag.TagId)
    )
);
