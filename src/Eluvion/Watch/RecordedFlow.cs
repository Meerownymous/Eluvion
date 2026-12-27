using System.Runtime.CompilerServices;
using Eluvion.Flow;

namespace Eluvion.Watch;

/// <summary>A flow spawning what the given flow spawns, each value kept by a recording as it is handed on.</summary>
public sealed class RecordedFlow<T>(IFlow<T> origin, IRecording recording)
    : FlowEnvelope<T>(
        Recorded(origin, $"{origin}", recording)
    )
{
    // the values of the given flow, each kept as a passage under the text of the flow, which it reads once, here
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
