using Tonga;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The given pairs as a map that keeps the first of several pairs of one key.</summary>
public sealed class FirstPairMap<TKey, TValue>(Func<IEnumerable<IPair<TKey, TValue>>> pairs) : MapEnvelope<TKey, TValue>(
    new AsMap<TKey, TValue>(() =>
        pairs()
            .DistinctBy(pair => pair.Key())
    )
);
