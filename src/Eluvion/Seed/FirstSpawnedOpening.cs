using Eluvion.Opening;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with the first value the flow spawns, if there is one.</summary>
public sealed class FirstSpawnedOpening<T>() : OpeningEnvelope<IFlow<T>, ISeed<IOptional<T>>>((origin, extending) =>
    new ExtendedSeed<IOptional<T>>(new FirstSpawned<T>(origin), extending)
);

public static partial class SeedSmarts
{
    /// <summary>Seed with the first value this flow spawns, if there is one.</summary>
    public static ISeed<IOptional<T>> FirstSpawned<T>(this IFlow<T> flow) =>
        flow.Opened(new FirstSpawnedOpening<T>());
}
