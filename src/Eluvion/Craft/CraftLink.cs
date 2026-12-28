namespace Eluvion.Craft;

/// <summary>Two crafts whose transformations are composed in sequence.</summary>
public sealed class CraftLink<TIn,TInAndOut,TOut>(
    ICraft<TIn,TInAndOut> first,
    ICraft<TInAndOut,TOut> second
) : CraftEnvelope<TIn, TOut>(async value =>
{
    var crafted = await first.Yield(value);
    return await second.Yield(crafted);
})
{ }
