using Apia;
using Apia.Memory;
using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>The timelines of the person wished for.</summary>
public sealed class OwnedTimelines(IRecall recall) : CraftEnvelope<TimelinesByOwner.Wish, IEnumerable<Timeline>>(async wish =>
    await recall.Entities<Timeline>()
        .Matching(timeline => timeline.OwnerId == wish.OwnerId)
        .ToListAsync()
);
