using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>A seed with an effect applied to its value.</summary>
public sealed class EffectSeed<T>(ISeed<T> origin, IEffect<T> effect) : SeedEnvelope<T>(
    origin.Effect(effect)
)
{
    /// <summary>A seed with an action applied to its value.</summary>
    public EffectSeed(ISeed<T> origin, Action<T> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }

    /// <summary>A seed with an async function applied to its value.</summary>
    public EffectSeed(ISeed<T> origin, Func<T, Task> valueAsAct) : this(origin, new AsEffect<T>(valueAsAct))
    { }
}
