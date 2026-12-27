namespace Eluvion.Effect;

/// <summary>An effect with a trigger fired ahead of it.</summary>
public sealed class EffectAfterTrigger<T>(ITrigger origin, IEffect<T> effect) : EffectEnvelope<T>(
    origin.Effect(effect)
)
{
    /// <summary>An action applied after a trigger fired.</summary>
    public EffectAfterTrigger(ITrigger origin, Action<T> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }

    /// <summary>An async function applied after a trigger fired.</summary>
    public EffectAfterTrigger(ITrigger origin, Func<T, Task> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }
}
