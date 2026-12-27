using Eluvion.Effect;

namespace Eluvion.Craft;

/// <summary>A craft with an effect applied to its output.</summary>
public sealed class EffectAfterCraft<TIn, TOut>(ICraft<TIn, TOut> origin, IEffect<TOut> effect) : CraftEnvelope<TIn, TOut>(
    origin.Effect(effect)
)
{
    /// <summary>A craft with an action applied to its output.</summary>
    public EffectAfterCraft(ICraft<TIn, TOut> origin, Action<TOut> valueAsAct) : this(origin, new AsEffect<TOut>(valueAsAct))
    { }

    /// <summary>A craft with an async function applied to its output.</summary>
    public EffectAfterCraft(ICraft<TIn, TOut> origin, Func<TOut, Task> valueAsAct) : this(origin, new AsEffect<TOut>(valueAsAct))
    { }
}
