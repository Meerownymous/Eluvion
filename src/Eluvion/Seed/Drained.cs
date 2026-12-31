namespace Eluvion.Seed;

/// <summary>Seed with everything a flow spawned.</summary>
public sealed class Drained<T>(IFlow<T> flow) : SeedEnvelope<IEnumerable<T>>(async cancel =>
{
    var drained = new List<T>();
    await foreach (var spawned in flow.Yield(cancel))
    {
        cancel.ThrowIfCancellationRequested();
        drained.Add(spawned);
    }
    return drained;
})
{ }

public static partial class SeedSmarts
{
    /// <summary>Seed with everything this flow spawns.</summary>
    public static ISeed<IEnumerable<T>> Drained<T>(this IFlow<T> flow) =>
        flow.Opened(new DrainedOpening<T>());
}
