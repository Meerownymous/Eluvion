using Eluvion.Opening;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with the last value the flow spawns, if there is one.</summary>
public sealed class LastSpawnedOpening<T>() : OpeningEnvelope<IFlow<T>, ISeed<IOptional<T>>>((origin, extending) =>
    new ExtendedSeed<IOptional<T>>(new LastSpawned<T>(origin), extending)
);

public static partial class SeedSmarts
{
    /// <summary>Seed with the last value this flow spawns, if there is one.</summary>
    public static ISeed<IOptional<T>> LastSpawned<T>(this IFlow<T> flow) =>
        flow.Opened(new LastSpawnedOpening<T>());
}
