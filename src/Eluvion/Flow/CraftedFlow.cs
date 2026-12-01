using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>A flow whose every value has been transformed by a craft.</summary>
public sealed class CraftedFlow<TIn, TOut>(IFlow<TIn> origin, ICraft<TIn, TOut> craft)
    : FlowEnvelope<TOut>(ct => Crafted(origin, craft, ct))
{
    private static async IAsyncEnumerable<TOut> Crafted(
        IFlow<TIn> origin, ICraft<TIn, TOut> craft, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in origin.Yield(ct))
            yield return await craft.Yield(spawned);
    }
}
