using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>Reversible section to open on a section, which sends its failed reversals to the given failure bucket.</summary>
public sealed class ReversibleSectionOpening<T, TOutcome>(IEffect<ReversalFailure<T>> failureBucket)
    : OpeningEnvelope<ISection<T, TOutcome>, IReversibleSection<T, T, TOutcome>>((origin, extending) =>
        new ExtendedReversibleSection<T, T, TOutcome>(
            new OpenedReversibleSection<T, T, TOutcome>(
                origin,
                new AsReversible<T>(
                    extending.Extended(failureBucket)
                )
            ),
            extending
        )
    );
