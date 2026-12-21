using Eluvion.Extend;

namespace Eluvion.Reversible;

/// <summary>A reversible section to open on a section, its failed reversals going to the given failure bucket.</summary>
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
