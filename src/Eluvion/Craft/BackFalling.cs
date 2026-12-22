using Eluvion.Fact;

namespace Eluvion.Craft;

/// <summary>A craft that yields through its fallback where the given craft throws anything but a cancellation.</summary>
public sealed class BackFalling<TIn, TOut>(ICraft<TIn, TOut> craft, ICraft<TIn, TOut> fallback)
    : CraftEnvelope<TIn, TOut>(value => Crafted(craft, fallback, value))
{
    /// <summary>A craft that yields what the function gives where the craft throws anything but a cancellation.</summary>
    public BackFalling(ICraft<TIn, TOut> craft, Func<TOut> fallback) : this(craft, new AsCraft<TIn, TOut>(_ => fallback()))
    { }

    private static async Task<TOut> Crafted(ICraft<TIn, TOut> craft, ICraft<TIn, TOut> fallback, TIn value)
    {
        TOut crafted;
        try
        {
            crafted = await craft.Yield(value);
        }
        catch (OperationCanceledException cancellation) when (
            new IsCalledOff()
                .Holds(cancellation)
        )
        {
            // a run that was called off asks for no other answer
            throw;
        }
        catch (Exception)
        {
            crafted = await fallback.Yield(value);
        }
        return crafted;
    }
}
