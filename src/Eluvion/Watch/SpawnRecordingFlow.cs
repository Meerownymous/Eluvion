using System.Runtime.CompilerServices;
using Eluvion.Flow;

namespace Eluvion.Watch;

/// <summary>A flow spawning what the given flow spawns, each value kept by a recording as it is handed on.</summary>
public sealed class SpawnRecordingFlow<T>(IFlow<T> origin, IRecording recording)
    : FlowEnvelope<T>(ct => Recorded(origin, recording, ct))
{
    private static async IAsyncEnumerable<T> Recorded(
        IFlow<T> origin, IRecording recording, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in origin.Yield(ct))
        {
            await recording.Record(
                new Passage(
                    origin.GetType(),
                    Deed.Spawned,
                    Boxed(spawned)
                )
            );
            yield return spawned;
        }
    }

    // the compiler holds a value of an open type possibly null; a passage keeps an empty text in its place
    private static object Boxed(T value) => value is { } some ? some : string.Empty;
}
