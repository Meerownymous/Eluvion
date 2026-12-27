namespace Eluvion.Reversible;

/// <summary>A reversible section on a seed, its failed reversals going to the failure bucket.</summary>
public sealed class ReversibleSeedWithBucket<T>(ISeed<T> origin, IEffect<ReversalFailure<T>> failureBucket) : ReversibleSeedEnvelope<T, T>(
    origin.Opened(
        new ReversibleSeedOpening<T>(failureBucket)
    )
);
