namespace Eluvion.Seed;

/// <summary>A seed holding everything a flow spawns.</summary>
public sealed class DrainedSeed<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IEnumerable<T>>(
    flow.Opened(
        new DrainedOpening<T>(ct)
    )
);
