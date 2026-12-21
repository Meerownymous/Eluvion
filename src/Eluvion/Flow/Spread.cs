using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>A flow spawning every value a seed yielded, one after another.</summary>
public sealed class Spread<T> : FlowEnvelope<T>
{
    /// <summary>A flow spawning every item of the collection the given seed yielded.</summary>
    public Spread(ISeed<IEnumerable<T>> origin) : base(ct => Spawned(origin, ct))
    { }

    /// <summary>A flow spawning every value of the async sequence the given seed yielded, as it arrives.</summary>
    public Spread(ISeed<IAsyncEnumerable<T>> origin) : base(ct => Spawned(origin, ct))
    { }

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

    private static async IAsyncEnumerable<T> Spawned(
        ISeed<IAsyncEnumerable<T>> origin, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in
            (await origin.Yield())
                .WithCancellation(ct)
        )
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

    /// <summary>A flow spawning every value of the async sequence this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IAsyncEnumerable<T>> origin) =>
        origin.Opened(
            new AsyncSpreadOpening<T>()
        );
}
