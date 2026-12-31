using Eluvion.Trigger;

namespace Eluvion.Watch;

/// <summary>Trigger that records that it fired, or what it threw.</summary>
public sealed class RecordedTrigger(ITrigger origin, IRecording recording)
    : TriggerEnvelope(
        Recorded(origin, $"{origin}", recording)
    )
{
    private static Func<CancellationToken, Task> Recorded(ITrigger origin, string step, IRecording recording) =>
        async cancel =>
        {
            try
            {
                await origin.Fire(cancel);
            }
            catch (Exception cause)
            {
                await recording.Record(new Passage(step, Deed.Threw, cause));
                throw;
            }
            await recording.Record(new Passage(step, Deed.Fired, string.Empty));
        };
}
