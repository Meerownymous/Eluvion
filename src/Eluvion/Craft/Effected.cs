namespace Eluvion.Craft;

/// <summary>Craft that runs an effect on its input before transforming it.</summary>
public sealed class Effected<TIn, TOut>(IEffect<TIn> effect, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(async (value, cancel) =>
    {
        await effect.Act(value, cancel);
        cancel.ThrowIfCancellationRequested();
        return await craft.Yield(value, cancel);
    })
{ }
