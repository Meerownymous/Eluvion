using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>A reversible section to open on a section, its failed reversals going to the given failure bucket.</summary>
public sealed class ReversibleSectionOpening<T, TOutcome>(IEffect<ReversalFailure<T>> failureBucket)
    : IOpening<ISection<T, TOutcome>, IReversibleSection<T, T, TOutcome>>
{
    public IReversibleSection<T, T, TOutcome> Plain(ISection<T, TOutcome> origin) =>
        new OpenedReversibleSection<T, T, TOutcome>(
            origin,
            new AsReversible<T>(failureBucket)
        );

    public IReversibleSection<T, T, TOutcome> Watched(ISection<T, TOutcome> origin, IRecording recording) =>
        new WatchedReversibleSection<T, T, TOutcome>(
            new ReversibleSectionOpening<T, TOutcome>(
                new WatchedEffect<ReversalFailure<T>>(failureBucket, recording)
            ).Plain(
                new WatchedSection<T, TOutcome>(origin, recording)
            ),
            recording
        );
}
