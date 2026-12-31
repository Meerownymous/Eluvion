using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>Flow with each value transformed by a craft.</summary>
public sealed class CraftedFlow<TIn, TOut>(IFlow<TIn> inner, ICraft<TIn, TOut> craft)
    : FlowEnvelope<TOut>(cancel => Crafted(inner, craft, cancel))
{
    private static async IAsyncEnumerable<TOut> Crafted(
        IFlow<TIn> inner, ICraft<TIn, TOut> craft, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        await foreach (var spawned in inner.Yield(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            yield return await craft.Yield(spawned, cancel);
        }
    }
}
