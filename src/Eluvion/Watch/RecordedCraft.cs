using Eluvion.Craft;

namespace Eluvion.Watch;

/// <summary>Craft that records what it took, and what it yielded or threw.</summary>
public sealed class RecordedCraft<TIn, TOut>(ICraft<TIn, TOut> origin, IRecording recording)
    : CraftEnvelope<TIn, TOut>(
        Recorded(origin, $"{origin}", recording)
    )
{
    private static Func<TIn, CancellationToken, Task<TOut>> Recorded(ICraft<TIn, TOut> origin, string step, IRecording recording) =>
        async (value, cancel) =>
        {
            await recording.Record(
                new Passage(
                    step,
                    Deed.Took,
                    new Boxed<TIn>(value)
                        .Value()
                )
            );
            TOut crafted;
            try
            {
                crafted = await origin.Yield(value, cancel);
            }
            catch (Exception cause)
            {
                await recording.Record(new Passage(step, Deed.Threw, cause));
                throw;
            }
            await recording.Record(
                new Passage(
                    step,
                    Deed.Yielded,
                    new Boxed<TOut>(crafted)
                        .Value()
                )
            );
            return crafted;
        };
}
