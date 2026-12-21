using Eluvion.Trigger;

namespace Eluvion.Extend;

/// <summary>A trigger whose passages the given recording keeps: that it fired, or what it threw.</summary>
public sealed class RecordedTrigger(ITrigger origin, IRecording recording)
    : TriggerEnvelope(
        Recorded(
            origin,
            origin.GetType(),
            recording
        )
    )
{
    // the trigger that keeps a passage for each deed of the given one, the class of which it reads once, here
    private static Func<Task> Recorded(ITrigger origin, Type step, IRecording recording) =>
        async () =>
        {
            try
            {
                await origin.Fire();
            }
            catch (Exception cause)
            {
                await recording.Record(
                    new Passage(step, Deed.Threw, cause)
                );
                throw;
            }
            await recording.Record(
                new Passage(step, Deed.Fired, string.Empty)
            );
        };
}
