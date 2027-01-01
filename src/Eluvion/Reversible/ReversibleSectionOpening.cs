using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>Reversible section to open on a section, which sends its failed reversals to the given failure bucket.</summary>
public sealed class ReversibleSectionOpening<T, TOutcome>(IEffect<ReversalFailure<T>> failureBucket)
    : OpeningEnvelope<ISection<T, TOutcome>, IReversibleSection<T, T, TOutcome>>((origin, extending) =>
        new ExtendedReversibleSection<T, T, TOutcome>(
            new OpenedReversibleSection<T, T, TOutcome>(
                origin,
                new AsReversible<T>(extending.Extended(failureBucket))
            ),
            extending
        )
    );

public static partial class ReversibleSmarts
{
    /// <summary>Reversible section opened on this section, which sends its failed reversals to the given failure bucket.</summary>
    public static IReversibleSection<T, T, TOutcome> Reversible<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<ReversalFailure<T>> failureBucket
    ) =>
        origin.Opened(new ReversibleSectionOpening<T, TOutcome>(failureBucket));
}
