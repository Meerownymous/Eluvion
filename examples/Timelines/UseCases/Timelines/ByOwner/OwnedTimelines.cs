using Apia;
using Apia.Memory;
using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>The timelines of the person wished for, read as they are asked for.</summary>
public sealed class OwnedTimelines(IRecall recall) : CraftEnvelope<TimelinesByOwner.Wish, IAsyncEnumerable<Timeline>>(wish =>
    recall.Entities<Timeline>()
        .Matching(timeline => timeline.OwnerId == wish.OwnerId)
);
