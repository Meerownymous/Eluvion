namespace Eluvion.Seed;

/// <summary>A seed holding everything a flow spawns.</summary>
public sealed class DrainedSeed<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IEnumerable<T>>(
    flow.Opened(
        new DrainedOpening<T>(ct)
    )
);

public static partial class SeedSmarts
{
    /// <summary>A seed holding everything this flow spawns.</summary>
    public static ISeed<IEnumerable<T>> Drained<T>(this IFlow<T> flow, CancellationToken ct = default) =>
        new DrainedSeed<T>(flow, ct);
}
