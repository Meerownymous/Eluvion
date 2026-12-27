namespace Eluvion.Effect;

/// <summary>An effect applied after another one, to the same value.</summary>
public sealed class EffectAfterEffect<T>(IEffect<T> origin, IEffect<T> effect) : EffectEnvelope<T>(
    origin.Effect(effect)
)
{
    /// <summary>An action applied after an effect.</summary>
    public EffectAfterEffect(IEffect<T> origin, Action<T> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }

    /// <summary>An async function applied after an effect.</summary>
    public EffectAfterEffect(IEffect<T> origin, Func<T, Task> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }
}
