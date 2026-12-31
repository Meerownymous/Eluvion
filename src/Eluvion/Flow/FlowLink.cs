using System.Runtime.CompilerServices;

namespace Eluvion.Flow;

/// <summary>Flow that runs a cancellable async function on every value it spawns.</summary>
public sealed class FlowLink<T>(IFlow<T> inner, Func<T, CancellationToken, Task> valueAsAct)
    : FlowEnvelope<T>(cancel => ActOnEach(inner, valueAsAct, cancel))
{
    /// <summary>Flow that runs an async function on every value it spawns.</summary>
    public FlowLink(IFlow<T> inner, Func<T, Task> valueAsAct) : this(inner, (value, _) => valueAsAct(value))
    { }

    /// <summary>Flow that fires the given trigger after every spawned value.</summary>
    public FlowLink(IFlow<T> inner, ITrigger trigger) : this(inner, (_, cancel) => trigger.Fire(cancel))
    { }

    /// <summary>Flow that applies the given effect to every spawned value.</summary>
    public FlowLink(IFlow<T> inner, IEffect<T> effect) : this(inner, effect.Act)
    { }

    private static async IAsyncEnumerable<T> ActOnEach(
        IFlow<T> inner, Func<T, CancellationToken, Task> valueAsAct, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        await foreach (var spawned in inner.Yield(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            await valueAsAct(spawned, cancel);
            yield return spawned;
        }
    }
}
