using Eluvion.Effect;

namespace Eluvion.Watch;

/// <summary>An effect whose passages the given recording keeps: the value it acted on, or what it threw.</summary>
public sealed class WatchedEffect<T>(IEffect<T> origin, IRecording recording)
    : EffectEnvelope<T>(value => Recorded(origin, recording, value))
{
    private static async Task Recorded(IEffect<T> origin, IRecording recording, T value)
    {
        try
        {
            await origin.Act(value);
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
                Deed.Acted,
                Boxed(value)
            )
        );
    }

    // the compiler holds a value of an open type possibly null; a passage keeps an empty text in its place
    private static object Boxed(T value) => value is { } some ? some : string.Empty;
}
