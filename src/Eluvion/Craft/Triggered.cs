namespace Eluvion.Craft;

/// <summary>A craft that has fired a trigger before transforming its input.</summary>
public sealed class Triggered<TIn, TOut>(ITrigger trigger, ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(async value =>
    {
        await trigger.Fire();
        return await craft.Yield(value);
    })
{ }
