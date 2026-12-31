using System.Runtime.CompilerServices;
using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>Seed that runs a cancellable async function on the value it yields.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class SeedLink<TSeed>(ISeed<TSeed> inner, Func<TSeed, CancellationToken, Task> valueAsAct)
    : SeedEnvelope<TSeed>(
        new CraftedSeed<TSeed, TSeed>(
            inner,
            new Unchanged<TSeed>(valueAsAct)
        )
    )
{
    /// <summary>Seed that runs an async function on the value it yields.</summary>
    public SeedLink(ISeed<TSeed> inner, Func<TSeed, Task> valueAsAct) : this(inner, (value, _) => valueAsAct(value))
    { }

    /// <summary>Seed that fires the given trigger after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, ITrigger trigger) : this(inner, (_, cancel) => trigger.Fire(cancel))
    { }

    /// <summary>Seed that applies the given effect to its value after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, IEffect<TSeed> effect) : this(inner, effect.Act)
    { }
}
