using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed holding the first value a flow spawns, if it spawns one.</summary>
public sealed class FirstSpawnedSeed<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IOptional<T>>(
    flow.Opened(
        new FirstSpawnedOpening<T>(ct)
    )
);
