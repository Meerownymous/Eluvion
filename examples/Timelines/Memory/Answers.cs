using Apia.Memory;
using Apia.Query;
using Eluvion.Flow;

namespace Timelines.Memory;

/// <summary>The results of the query as the recall answers it, asked at every yield.</summary>
public sealed class Answers<T>(IRecall recall, IAggregateQuery<T> query) : FlowEnvelope<T>(_ =>
    recall.Aggregate(query)
);
