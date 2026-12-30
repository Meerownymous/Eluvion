using Eluvion.Craft;

namespace Apia.Steps;

/// <summary>Values as a list, in the order they came.</summary>
public sealed class Listed<T>() : CraftEnvelope<IEnumerable<T>, IReadOnlyList<T>>(values =>
    values.ToList()
);
