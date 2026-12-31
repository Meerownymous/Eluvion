namespace Eluvion.Craft;

/// <summary>Craft that fires a trigger before transforming its input.</summary>
public sealed class Triggered<TIn, TOut>(ITrigger trigger, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(
        new CraftLink<TIn, TIn, TOut>(
            new Unchanged<TIn>(trigger),
            craft
        )
    )
{ }
