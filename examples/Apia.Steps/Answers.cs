using Apia.Memory;
using Apia.Query;
using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>The results the recall answers to the query the value asks, in the order of the query.</summary>
public sealed class Answers<TIn, T>(IRecall recall, Func<TIn, IAggregateQuery<T>> valueAsQuery)
    : CraftEnvelope<TIn, IReadOnlyList<T>>(async value =>
        await recall.Aggregate(
            valueAsQuery(value)
        ).ToListAsync()
    );
