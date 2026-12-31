using Eluvion.Effect;

namespace Eluvion.Craft;

/// <summary>Effect that runs the given craft on its input and discards the output.</summary>
public sealed class CraftAsEffect<TIn,TOut>(
    ICraft<TIn, TOut> craft
) : EffectEnvelope<TIn>(async (value, cancel) => await craft.Yield(value, cancel))
{ }