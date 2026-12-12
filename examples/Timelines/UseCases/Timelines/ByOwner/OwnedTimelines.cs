using Apia;
using Apia.Memory;
using Eluvion.Flow;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Every timeline of the person, read at every yield.</summary>
public sealed class OwnedTimelines(IRecall recall, Guid ownerId) : FlowEnvelope<Timeline>(_ =>
    recall.Matching<Timeline>(timeline => timeline.OwnerId == ownerId)
);
