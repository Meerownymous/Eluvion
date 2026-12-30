using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>Flow with each value transformed by a craft.</summary>
public sealed class CraftedFlow<TIn, TOut>(IFlow<TIn> inner, ICraft<TIn, TOut> craft)
    : FlowEnvelope<TOut>(ct => Crafted(inner, craft, ct))
{
    private static async IAsyncEnumerable<TOut> Crafted(
        IFlow<TIn> inner, ICraft<TIn, TOut> craft, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in inner.Yield(ct))
            yield return await craft.Yield(spawned);
    }
}
