using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>A reversible section to open on a seed, its failed reversals going to the given failure bucket.</summary>
public sealed class ReversibleSeedOpening<T>(IEffect<ReversalFailure<T>> failureBucket)
    : IOpening<ISeed<T>, IReversibleSeed<T, T>>
{
    public IReversibleSeed<T, T> Plain(ISeed<T> origin) =>
        new OpenedReversibleSeed<T, T>(
            origin,
            new AsReversible<T>(failureBucket)
        );

    public IReversibleSeed<T, T> Watched(ISeed<T> origin, IRecording recording) =>
        new WatchedReversibleSeed<T, T>(
            new ReversibleSeedOpening<T>(
                new WatchedEffect<ReversalFailure<T>>(failureBucket, recording)
            ).Plain(
                new WatchedSeed<T>(origin, recording)
            ),
            recording
        );
}
