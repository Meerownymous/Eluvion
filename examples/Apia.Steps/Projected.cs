using Apia.Memory;
using Apia.Query;
using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>What the recall answers to the projection query the value asks.</summary>
public sealed class Projected<TIn, T>(IRecall recall, Func<TIn, IProjectionQuery<T>> valueAsQuery) : CraftEnvelope<TIn, T>(value =>
    recall.Projection(
        valueAsQuery(value)
    )
);
