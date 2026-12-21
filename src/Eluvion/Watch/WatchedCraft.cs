using Eluvion.Craft;

namespace Eluvion.Watch;

/// <summary>A craft whose passages the given recording keeps: what it took, and what it yielded or threw.</summary>
public sealed class WatchedCraft<TIn, TOut>(ICraft<TIn, TOut> origin, IRecording recording)
    : CraftEnvelope<TIn, TOut>(value => Recorded(origin, recording, value))
{
    private static async Task<TOut> Recorded(ICraft<TIn, TOut> origin, IRecording recording, TIn value)
    {
        await recording.Record(
            new Passage(
                origin.GetType(),
                Deed.Took,
                Boxed(value)
            )
        );
        TOut crafted;
        try
        {
            crafted = await origin.Yield(value);
        }
        catch (Exception cause)
        {
            await recording.Record(
                new Passage(origin.GetType(), Deed.Threw, cause)
            );
            throw;
        }
        await recording.Record(
            new Passage(
                origin.GetType(),
                Deed.Yielded,
                Boxed(crafted)
            )
        );
        return crafted;
    }

    // the compiler holds a value of an open type possibly null; a passage keeps an empty text in its place
    private static object Boxed<TValue>(TValue value) => value is { } some ? some : string.Empty;
}
