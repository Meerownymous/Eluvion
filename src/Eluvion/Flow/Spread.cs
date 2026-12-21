using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>A flow spawning every item a seed yielded, one after another.</summary>
public sealed class Spread<T>(ISeed<IEnumerable<T>> origin) : FlowEnvelope<T>(ct => Spawned(origin, ct))
{
    private static async IAsyncEnumerable<T> Spawned(
        ISeed<IEnumerable<T>> origin, [EnumeratorCancellation] CancellationToken ct
    )
    {
        foreach (var spawned in await origin.Yield())
        {
            ct.ThrowIfCancellationRequested();
            yield return spawned;
        }
    }
}

public static partial class FlowSmarts
{
    /// <summary>A flow spawning every item this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IEnumerable<T>> origin) =>
        origin.Opened(
            new SpreadOpening<T>()
        );
}
