using Apia.Memory;
using Apia.Query;
using Eluvion.Flow;

namespace Apia.Steps;

/// <summary>The results of the query as the recall answers it, asked at every yield.</summary>
public sealed class Answers<T>(IRecall recall, IAggregateQuery<T> query) : FlowEnvelope<T>(_ =>
    recall.Aggregate(query)
);
