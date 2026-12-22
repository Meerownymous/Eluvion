using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Every tag on the post staged as deleted in the branch.</summary>
public sealed class TagsGone(IBranch branch) : EffectEnvelope<Deleted>(
    new QueriedGone<Deleted, Tag, Tag>(
        branch,
        gone => new TagsByPostsQuery([gone.Id]),
        tag => tag.TagId
    )
);
