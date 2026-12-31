namespace Eluvion.Craft;

/// <summary>Two crafts in a row, where the second one gets the output of the first.</summary>
public sealed class CraftLink<TIn,TInAndOut,TOut>(
    ICraft<TIn,TInAndOut> first,
    ICraft<TInAndOut,TOut> second
) : CraftEnvelope<TIn, TOut>(async (value, cancel) =>
{
    var crafted = await first.Yield(value, cancel);
    cancel.ThrowIfCancellationRequested();
    return await second.Yield(crafted, cancel);
})
{ }
