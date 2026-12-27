using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed holding the last value a flow spawns, if it spawns one.</summary>
public sealed class LastSpawnedSeed<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IOptional<T>>(
    flow.Opened(
        new LastSpawnedOpening<T>(ct)
    )
);

public static partial class SeedSmarts
{
    /// <summary>A seed holding the last value this flow spawns, if it spawns one.</summary>
    public static ISeed<IOptional<T>> LastSpawned<T>(this IFlow<T> flow, CancellationToken ct = default) =>
        new LastSpawnedSeed<T>(flow, ct);
}
