namespace Eluvion.Seed;

/// <summary>Seed with everything a flow spawned.</summary>
public sealed class Drained<T>(IFlow<T> flow, CancellationToken ct = default) : SeedEnvelope<IEnumerable<T>>(async () =>
{
    var drained = new List<T>();
    await foreach (var spawned in flow.Yield(ct))
        drained.Add(spawned);
    return drained;
})
{ }

public static partial class SeedSmarts
{
    /// <summary>Seed with everything this flow spawns.</summary>
    public static ISeed<IEnumerable<T>> Drained<T>(this IFlow<T> flow, CancellationToken ct = default) =>
        flow.Opened(new DrainedOpening<T>(ct));
}
