using Apia;
using Apia.Memory;
using Eluvion.Craft;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Timelines of the person in the wish, read only as you ask for them.</summary>
public sealed class OwnedTimelines(IRecall recall) : CraftEnvelope<TimelinesByOwner.Wish, IAsyncEnumerable<Timeline>>(wish =>
    recall.Entities<Timeline>()
        .Matching(timeline => timeline.OwnerId == wish.OwnerId)
);
