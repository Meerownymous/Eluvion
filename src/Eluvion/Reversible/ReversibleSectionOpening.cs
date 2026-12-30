using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>Reversible section to open on a section, which sends its failed reversals to the given failure bucket.</summary>
public sealed class ReversibleSectionOpening<T, TOutcome>(IEffect<ReversalFailure<T>> failureBucket)
    : IOpening<ISection<T, TOutcome>, IReversibleSection<T, T, TOutcome>>
{
    public IReversibleSection<T, T, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        new ExtendedReversibleSection<T, T, TOutcome>(
            new OpenedReversibleSection<T, T, TOutcome>(
                origin,
                new AsReversible<T>(
                    extending.Extended(failureBucket)
                )
            ),
            extending
        );
}
