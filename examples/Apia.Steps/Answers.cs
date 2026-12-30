using Apia.Memory;
using Apia.Query;
using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>Results of an aggregate query in the query's order, read only as you ask for them.</summary>
public sealed class Answers<T>(IRecall recall) : CraftEnvelope<IAggregateQuery<T>, IAsyncEnumerable<T>>(query =>
    recall.Aggregate(query)
);
