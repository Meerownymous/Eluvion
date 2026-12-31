namespace Eluvion.Craft;

/// <summary>Craft that uses its fallback if the given craft throws anything but a cancellation.</summary>
public sealed class BackFalling<TIn, TOut>(ICraft<TIn, TOut> craft, ICraft<TIn, TOut> fallback)
    : CraftEnvelope<TIn, TOut>((value, cancel) => Crafted(craft, fallback, value, cancel))
{
    /// <summary>Craft that yields the function's result if the given craft throws anything but a cancellation.</summary>
    public BackFalling(ICraft<TIn, TOut> craft, Func<TOut> fallback) : this(craft, new AsCraft<TIn, TOut>(_ => fallback()))
    { }

    private static async Task<TOut> Crafted(
        ICraft<TIn, TOut> craft, ICraft<TIn, TOut> fallback, TIn value, CancellationToken cancel
    )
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
        catch (Exception)
        {
            cancel.ThrowIfCancellationRequested();
            crafted = await fallback.Yield(value, cancel);
        }
        return crafted;
    }
}
