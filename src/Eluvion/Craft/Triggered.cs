namespace Eluvion.Craft;

/// <summary>Craft that fires a trigger before transforming its input.</summary>
public sealed class Triggered<TIn, TOut>(ITrigger trigger, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(async (value, cancel) =>
    {
        await trigger.Fire(cancel);
        cancel.ThrowIfCancellationRequested();
        return await craft.Yield(value, cancel);
    })
{ }
