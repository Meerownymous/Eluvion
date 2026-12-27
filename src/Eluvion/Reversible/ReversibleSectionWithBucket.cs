namespace Eluvion.Reversible;

/// <summary>A reversible section on a section, its failed reversals going to the failure bucket.</summary>
public sealed class ReversibleSectionWithBucket<T, TOutcome>(
    ISection<T, TOutcome> origin,
    IEffect<ReversalFailure<T>> failureBucket
) : ReversibleSectionEnvelope<T, T, TOutcome>(
    origin.Opened(
        new ReversibleSectionOpening<T, TOutcome>(failureBucket)
    )
);
