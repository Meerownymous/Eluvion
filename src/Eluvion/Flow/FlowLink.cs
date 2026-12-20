using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>A flow chained with a side effect on every value it spawns.</summary>
public sealed class FlowLink<T>(IFlow<T> inner, Func<T, Task> act)
    : FlowEnvelope<T>(ct => Acted(inner, act, ct))
{
    /// <summary>A flow firing the given trigger after every spawned value.</summary>
    public FlowLink(IFlow<T> inner, ITrigger trigger) : this(
        inner, async _ => await trigger.Fire()
    )
    { }

    /// <summary>A flow applying the given effect to every spawned value.</summary>
    public FlowLink(IFlow<T> inner, IEffect<T> effect) : this(inner, effect.Act)
    { }

    private static async IAsyncEnumerable<T> Acted(
        IFlow<T> inner, Func<T, Task> act, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in inner.Yield(ct))
        {
            await act(spawned);
            yield return spawned;
        }
    }
}
