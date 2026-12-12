using Eluvion.Craft;

namespace Timelines.Memory;

/// <summary>The values as a list, in the order they came.</summary>
public sealed class Listed<T>() : CraftEnvelope<IEnumerable<T>, IReadOnlyList<T>>(values =>
    values.ToList()
);
