using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>Flow that acts on every value it spawns.</summary>
public sealed class FlowLink<T>(IFlow<T> inner, Func<T, Task> valueAsAct)
    : FlowEnvelope<T>(ct => ActOnEach(inner, valueAsAct, ct))
{
    /// <summary>Flow that fires the given trigger after every spawned value.</summary>
    public FlowLink(IFlow<T> inner, ITrigger trigger) : this(inner, async _ => await trigger.Fire())
    { }

    /// <summary>Flow that applies the given effect to every spawned value.</summary>
    public FlowLink(IFlow<T> inner, IEffect<T> effect) : this(inner, effect.Act)
    { }

    private static async IAsyncEnumerable<T> ActOnEach(
        IFlow<T> inner, Func<T, Task> valueAsAct, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in inner.Yield(ct))
        {
            await valueAsAct(spawned);
            yield return spawned;
        }
    }
}
