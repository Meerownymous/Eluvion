using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>A flow to open on a seed of many values, spawning each of them.</summary>
public sealed class SpreadOpening<T> : IOpening<ISeed<IEnumerable<T>>, IFlow<T>>
{
    public IFlow<T> Plain(ISeed<IEnumerable<T>> origin) => new Spread<T>(origin);

    public IFlow<T> Watched(ISeed<IEnumerable<T>> origin, IRecording recording) =>
        new WatchedFlow<T>(
            new SpawnRecordingFlow<T>(
                new Spread<T>(
                    new WatchedSeed<IEnumerable<T>>(origin, recording)
                ),
                recording
            ),
            recording
        );
}
