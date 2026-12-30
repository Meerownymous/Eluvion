namespace Eluvion.Craft;

/// <summary>Craft that runs an effect on its input before transforming it.</summary>
public sealed class Effected<TIn, TOut>(IEffect<TIn> effect, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(async value =>
    {
        await effect.Act(value);
        return await craft.Yield(value);
    })
{ }
