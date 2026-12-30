namespace Eluvion.Craft;

/// <summary>Craft that runs an effect or a trigger and passes its input on unchanged.</summary>
public sealed class Unchanged<T>(Func<T, Task> valueAsAct) : CraftEnvelope<T, T>(value => Act(valueAsAct, value))
{
    /// <summary>Craft that applies the given effect to its input and then passes it on.</summary>
    public Unchanged(IEffect<T> effect) : this(effect.Act)
    { }

    /// <summary>Craft that fires the given trigger and then passes its input on.</summary>
    public Unchanged(ITrigger trigger) : this(async _ => await trigger.Fire())
    { }

    private static async Task<T> Act(Func<T, Task> valueAsAct, T value)
    {
        await valueAsAct(value);
        return value;
    }
}
