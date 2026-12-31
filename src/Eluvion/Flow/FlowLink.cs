using System.Runtime.CompilerServices;
using Eluvion.Craft;

namespace Eluvion.Flow;

/// <summary>Flow that runs a cancellable async function on every value it spawns.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class FlowLink<T>(IFlow<T> inner, Func<T, CancellationToken, Task> valueAsAct)
    : FlowEnvelope<T>(
        new CraftedFlow<T, T>(
            inner,
            new Unchanged<T>(valueAsAct)
        )
    )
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
}
