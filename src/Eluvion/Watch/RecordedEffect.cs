using Eluvion.Effect;

namespace Eluvion.Watch;

/// <summary>Effect that records the value it acted on, or what it threw.</summary>
public sealed class RecordedEffect<T>(IEffect<T> origin, IRecording recording)
    : EffectEnvelope<T>(
        Recorded(origin, $"{origin}", recording)
    )
{
    private static Func<T, CancellationToken, Task> Recorded(IEffect<T> origin, string step, IRecording recording) =>
        async (value, cancel) =>
        {
            try
            {
                await origin.Act(value, cancel);
            }
            catch (Exception cause)
            {
                await recording.Record(new Passage(step, Deed.Threw, cause));
                throw;
            }
            await recording.Record(
                new Passage(
                    step,
                    Deed.Acted,
                    new Boxed<T>(value)
                        .Value()
                )
            );
        };
}
