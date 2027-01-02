namespace Eluvion.Craft;

/// <summary>Craft that uses its fallback if the given craft throws anything but a cancellation.</summary>
public sealed class BackFalling<TIn, TOut>(
    ICraft<TIn, TOut> craft,
    ICraft<TIn, TOut> fallback
) : CraftEnvelope<TIn, TOut>(async (value, cancel) =>
{
    TOut crafted;
    try
    {
        crafted = await craft.Yield(value, cancel);
    }
    catch (OperationCanceledException)
    {
        throw;
    }
    catch (Exception) when (cancel.IsCancellationRequested is false)
    {
        crafted = await fallback.Yield(value, cancel);
    }
    return crafted;
})
{
    /// <summary>Craft that yields the function's result if the given craft throws anything but a cancellation.</summary>
    public BackFalling(ICraft<TIn, TOut> craft, Func<TOut> fallback) : this(craft, new AsCraft<TIn, TOut>(_ => fallback()))
    { }
}
