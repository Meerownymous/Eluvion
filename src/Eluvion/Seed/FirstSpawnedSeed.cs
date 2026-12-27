using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed holding the first value a flow spawns, if it spawns one.</summary>
public sealed class FirstSpawnedSeed<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IOptional<T>>(
    flow.Opened(
        new FirstSpawnedOpening<T>(ct)
    )
);

public static partial class SeedSmarts
{
    /// <summary>A seed holding the first value this flow spawns, if it spawns one.</summary>
    public static ISeed<IOptional<T>> FirstSpawned<T>(this IFlow<T> flow, CancellationToken ct = default) =>
        new FirstSpawnedSeed<T>(flow, ct);
}
