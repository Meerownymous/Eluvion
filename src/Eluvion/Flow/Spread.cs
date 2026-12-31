using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>Flow that spawns every value a seed yielded, one after another.</summary>
public sealed class Spread<T> : FlowEnvelope<T>
{
    /// <summary>Flow that spawns every item of the collection the given seed yielded.</summary>
    public Spread(ISeed<IEnumerable<T>> origin) : base(cancel => Spawned(origin, cancel))
    { }

    /// <summary>Flow that spawns every value of the async sequence the given seed yielded, as it arrives.</summary>
    public Spread(ISeed<IAsyncEnumerable<T>> origin) : base(cancel => Spawned(origin, cancel))
    { }

    private static async IAsyncEnumerable<T> Spawned(
        ISeed<IEnumerable<T>> origin, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        foreach (var spawned in await origin.Yield(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            yield return spawned;
        }
    }

    private static async IAsyncEnumerable<T> Spawned(
        ISeed<IAsyncEnumerable<T>> origin, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        await foreach (var spawned in
            (await origin.Yield(cancel))
                .WithCancellation(cancel)
        )
        {
            cancel.ThrowIfCancellationRequested();
            yield return spawned;
        }
    }
}

public static partial class FlowSmarts
{
    /// <summary>Flow that spawns every item this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IEnumerable<T>> origin) =>
        origin.Opened(new SpreadOpening<T>());

    /// <summary>Flow that spawns every value of the async sequence this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IAsyncEnumerable<T>> origin) =>
        origin.Opened(new AsyncSpreadOpening<T>());
}
