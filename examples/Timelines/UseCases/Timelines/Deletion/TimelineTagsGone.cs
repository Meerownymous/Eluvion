using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every tag on a post of the timeline staged as deleted in the branch.</summary>
public sealed class TimelineTagsGone(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new QueriedGone<TimelinePosts, Tag, Tag>(
        branch,
        gone => new TagsByPostsQuery(gone.PostIds),
        tag => tag.TagId
    )
);
