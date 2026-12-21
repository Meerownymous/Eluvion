using Eluvion.Craft;

namespace Eluvion.Extend;

/// <summary>A craft whose passages the given recording keeps: what it took, and what it yielded or threw.</summary>
public sealed class RecordedCraft<TIn, TOut>(ICraft<TIn, TOut> origin, IRecording recording)
    : CraftEnvelope<TIn, TOut>(
        Recorded(
            origin,
            origin.GetType(),
            recording
        )
    )
{
    // the craft that keeps a passage for each deed of the given one, the class of which it reads once, here
    private static Func<TIn, Task<TOut>> Recorded(ICraft<TIn, TOut> origin, Type step, IRecording recording) =>
        async value =>
        {
            await recording.Record(
                new Passage(
                    step,
                    Deed.Took,
                    new BoxedScalar<TIn>(value)
                        .Value()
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
                    new Passage(step, Deed.Threw, cause)
                );
                throw;
            }
            await recording.Record(
                new Passage(
                    step,
                    Deed.Yielded,
                    new BoxedScalar<TOut>(crafted)
                        .Value()
                )
            );
            return crafted;
        };
}
