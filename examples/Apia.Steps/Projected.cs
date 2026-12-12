using Apia.Memory;
using Apia.Query;
using Eluvion.Seed;

namespace Apia.Steps;

/// <summary>What the projection query answers of the recall.</summary>
public sealed class Projected<T>(IRecall recall, IProjectionQuery<T> query) : SeedEnvelope<T>(() =>
    recall.Projection(query)
);
