using System.Runtime.CompilerServices;
using Eluvion.Flow;

namespace Eluvion.Watch;

/// <summary>Flow that records each value it spawns.</summary>
public sealed class RecordedFlow<T>(IFlow<T> origin, IRecording recording)
    : FlowEnvelope<T>(
        Recorded(origin, $"{origin}", recording)
    )
{
    private static Func<CancellationToken, IAsyncEnumerable<T>> Recorded(IFlow<T> origin, string step, IRecording recording) =>
        ct => Spawned(origin, step, recording, ct);

    private static async IAsyncEnumerable<T> Spawned(
        IFlow<T> origin, string step, IRecording recording, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in origin.Yield(ct))
        {
            await recording.Record(
                new Passage(
                    step,
                    Deed.Spawned,
                    new Boxed<T>(spawned)
                        .Value()
                )
            );
            yield return spawned;
        }
    }
}
