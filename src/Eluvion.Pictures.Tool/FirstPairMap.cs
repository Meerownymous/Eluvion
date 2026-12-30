using Tonga;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Map of the given pairs that keeps the first one if several have the same key.</summary>
public sealed class FirstPairMap<TKey, TValue>(Func<IEnumerable<IPair<TKey, TValue>>> pairs) : MapEnvelope<TKey, TValue>(
    new AsMap<TKey, TValue>(() =>
        pairs()
            .DistinctBy(pair => pair.Key())
    )
);
