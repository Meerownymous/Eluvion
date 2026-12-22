using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The timeline staged as deleted in the branch.</summary>
public sealed class DeletedTimeline(IBranch branch) : EffectEnvelope<TimelinePosts>(gone =>
    branch.Delete<Timeline>(gone.TimelineId)
);
