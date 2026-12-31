using System.Runtime.CompilerServices;

namespace Eluvion.Craft;

/// <summary>Craft that runs a cancellable async function and passes its input on unchanged.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class Unchanged<T>(Func<T, CancellationToken, Task> valueAsAct)
    : CraftEnvelope<T, T>((value, cancel) => Act(valueAsAct, value, cancel))
{
    /// <summary>Craft that runs an async function and passes its input on unchanged.</summary>
    public Unchanged(Func<T, Task> valueAsAct) : this((value, _) => valueAsAct(value))
    { }

    /// <summary>Craft that applies the given effect to its input and then passes it on.</summary>
    public Unchanged(IEffect<T> effect) : this(effect.Act)
    { }

    /// <summary>Craft that fires the given trigger and then passes its input on.</summary>
    public Unchanged(ITrigger trigger) : this((_, cancel) => trigger.Fire(cancel))
    { }

    private static async Task<T> Act(Func<T, CancellationToken, Task> valueAsAct, T value, CancellationToken cancel)
    {
        await valueAsAct(value, cancel);
        return value;
    }
}
