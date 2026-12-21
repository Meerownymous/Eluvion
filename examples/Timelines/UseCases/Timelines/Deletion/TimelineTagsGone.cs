using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every tag on a post of the timeline staged as deleted in the branch.</summary>
public sealed class TimelineTagsGone(IBranch branch) : EffectEnvelope<TimelinePosts>(async gone =>
{
    await foreach (var tag in
        branch.Aggregate(
            new TagsByPostsQuery(gone.PostIds)
        )
    )
        await branch.Delete<Tag>(tag.TagId);
});
