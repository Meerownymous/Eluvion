using Eluvion.Trigger;

namespace Eluvion.Watch;

/// <summary>A trigger whose passages the given recording keeps: that it fired, or what it threw.</summary>
public sealed class WatchedTrigger(ITrigger origin, IRecording recording)
    : TriggerEnvelope(() => Recorded(origin, recording))
{
    private static async Task Recorded(ITrigger origin, IRecording recording)
    {
        try
        {
            await origin.Fire();
        }
        catch (Exception cause)
        {
            await recording.Record(
                new Passage(origin.GetType(), Deed.Threw, cause)
            );
            throw;
        }
        await recording.Record(
            new Passage(origin.GetType(), Deed.Fired, string.Empty)
        );
    }
}
