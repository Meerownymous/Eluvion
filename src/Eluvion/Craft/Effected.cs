namespace Eluvion.Craft;

/// <summary>A craft whose input has been given to an effect before being transformed.</summary>
public sealed class Effected<TIn, TOut>(IEffect<TIn> effect, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(value => Crafted(effect, craft, value))
{
    private static async Task<TOut> Crafted(IEffect<TIn> effect, ICraft<TIn, TOut> craft, TIn value)
    {
        await effect.Act(value);
        return await craft.Yield(value);
    }
}
