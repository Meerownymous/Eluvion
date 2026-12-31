namespace Eluvion.Craft;

/// <summary>Craft that runs an effect on its input before transforming it.</summary>
public sealed class Effected<TIn, TOut>(IEffect<TIn> effect, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(
        new CraftLink<TIn, TIn, TOut>(
            new Unchanged<TIn>(effect),
            craft
        )
    )
{ }
