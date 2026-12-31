using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>Craft that tries again if the given one throws, until the last attempt fails or the run is cancelled.</summary>
public sealed class Retrying<TIn, TOut>(ICraft<TIn, TOut> craft, int attempts)
    : CraftEnvelope<TIn, TOut>((value, cancel) => Crafted(craft, attempts, value, cancel))
{
    private static async Task<TOut> Crafted(ICraft<TIn, TOut> craft, int attempts, TIn value, CancellationToken cancel)
    {
        IOptional<TOut> crafted = new OptEmpty<TOut>();
        for (var attempt = 1; crafted.Has() is false; attempt++)
            try
            {
                cancel.ThrowIfCancellationRequested();
                crafted = new OptFull<TOut>(
                    await craft.Yield(value, cancel)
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
