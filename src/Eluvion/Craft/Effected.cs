namespace Eluvion.Craft;

/// <summary>A craft whose input has been given to an effect before being transformed.</summary>
public sealed class Effected<TIn, TOut>(IEffect<TIn> effect, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(
        new CraftLink<TIn, TIn, TOut>(
            new Unchanged<TIn>(effect),
            craft
        )
    )
{ }
