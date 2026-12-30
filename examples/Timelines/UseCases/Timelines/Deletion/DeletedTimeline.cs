using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Effect that stages the deletion of the timeline.</summary>
public sealed class DeletedTimeline(IBranch branch) : EffectEnvelope<TimelinePosts>(gone =>
    branch.Delete<Timeline>(gone.TimelineId)
);
