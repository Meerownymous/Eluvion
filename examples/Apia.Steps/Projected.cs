using Apia.Memory;
using Apia.Query;
using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>What the recall answers to the projection query.</summary>
public sealed class Projected<T>(IRecall recall) : CraftEnvelope<IProjectionQuery<T>, T>(query =>
    recall.Projection(query)
);
