using Eluvion.Effect;

namespace Eluvion.Extend;

/// <summary>An effect whose passages the given recording keeps: the value it acted on, or what it threw.</summary>
public sealed class RecordedEffect<T>(IEffect<T> origin, IRecording recording)
    : EffectEnvelope<T>(
        Recorded(
            origin,
            origin.GetType(),
            recording
        )
    )
{
    // the effect that keeps a passage for each deed of the given one, the class of which it reads once, here
    private static Func<T, Task> Recorded(IEffect<T> origin, Type step, IRecording recording) =>
        async value =>
        {
            try
            {
                await origin.Act(value);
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
                    Deed.Acted,
                    new BoxedScalar<T>(value)
                        .Value()
                )
            );
        };
}
