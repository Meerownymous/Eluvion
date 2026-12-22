using Apia.Memory;
using Apia.Query;
using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>The results the recall answers to the aggregate query, in the order of the query, read as they are asked for.</summary>
public sealed class Answers<T>(IRecall recall) : CraftEnvelope<IAggregateQuery<T>, IAsyncEnumerable<T>>(query =>
    recall.Aggregate(query)
);
