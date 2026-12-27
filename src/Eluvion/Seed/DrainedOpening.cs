using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>A seed to open on a flow, holding everything the flow spawns.</summary>
public sealed class DrainedOpening<T>(CancellationToken ct = default) : IOpening<IFlow<T>, ISeed<IEnumerable<T>>>
{
    public ISeed<IEnumerable<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IEnumerable<T>>(
            new AsSeed<IEnumerable<T>>(() => Drained(origin)),
            extending
        );

    private async Task<IEnumerable<T>> Drained(IFlow<T> origin)
    {
        var drained = new List<T>();
        await foreach (var spawned in origin.Yield(ct))
            drained.Add(spawned);
        return drained;
    }
}
