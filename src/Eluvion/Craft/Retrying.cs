using Eluvion.Fact;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>A craft that tries again where the given craft throws, until the last attempt throws on; a cancellation ends it at once.</summary>
public sealed class Retrying<TIn, TOut>(ICraft<TIn, TOut> craft, int attempts)
    : CraftEnvelope<TIn, TOut>(value => Crafted(craft, attempts, value))
{
    private static async Task<TOut> Crafted(ICraft<TIn, TOut> craft, int attempts, TIn value)
    {
        IOptional<TOut> crafted = new OptEmpty<TOut>();
        for (var attempt = 1; crafted.Has() is false; attempt++)
            try
            {
                crafted = new OptFull<TOut>(
                    await craft.Yield(value)
                );
            }
            catch (OperationCanceledException cancellation) when (
                new IsCalledOff()
                    .Holds(cancellation)
            )
            {
                // a run that was called off is not tried again
                throw;
            }
            catch (Exception) when (attempt < attempts)
            {
                // the next attempt follows
            }
        return crafted.Value();
    }
}
