using Apia;
using Apia.Memory;
using Eluvion.Flow;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Every timeline of the person, read at every yield.</summary>
public sealed class OwnedTimelines(IRecall recall, Guid ownerId) : FlowEnvelope<Timeline>(_ =>
    recall.Entities<Timeline>()
        .Matching(timeline => timeline.OwnerId == ownerId)
);
