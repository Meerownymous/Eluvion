using Eluvion.Effect;

namespace Eluvion.Flow;

/// <summary>A flow with an effect applied to every value.</summary>
public sealed class EffectFlow<T>(IFlow<T> origin, IEffect<T> effect) : FlowEnvelope<T>(
    origin.Effect(effect)
)
{
    /// <summary>A flow with an action applied to every value.</summary>
    public EffectFlow(IFlow<T> origin, Action<T> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }

    /// <summary>A flow with an async function applied to every value.</summary>
    public EffectFlow(IFlow<T> origin, Func<T, Task> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }
}
