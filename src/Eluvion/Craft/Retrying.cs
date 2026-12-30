using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>Craft that tries again if the given one throws, until the last attempt fails or the run is cancelled.</summary>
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
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception) when (attempt < attempts)
            {
            }
        return crafted.Value();
    }
}
