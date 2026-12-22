namespace Eluvion.Craft;

/// <summary>A craft whose output is its input, unchanged by the effect or trigger it fires.</summary>
public sealed class Unchanged<T>(Func<T, Task> valueAsAct) : CraftEnvelope<T, T>(value => Passed(valueAsAct, value))
{
    /// <summary>A craft passing its input on after applying the given effect to it.</summary>
    public Unchanged(IEffect<T> effect) : this(effect.Act)
    { }

    /// <summary>A craft passing its input on after firing the given trigger.</summary>
    public Unchanged(ITrigger trigger) : this(async _ => await trigger.Fire())
    { }

    private static async Task<T> Passed(Func<T, Task> valueAsAct, T value)
    {
        await valueAsAct(value);
        return value;
    }
}
