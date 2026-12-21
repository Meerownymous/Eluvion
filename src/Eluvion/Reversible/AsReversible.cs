namespace Eluvion.Reversible;

/// <summary>A section whose failed reversals go to the given failure bucket.</summary>
public sealed class AsReversible<TOrigin>(IEffect<ReversalFailure<TOrigin>> failureBucket)
    : ReversibleEnvelope<TOrigin, TOrigin>(
        new GatheredReversible<TOrigin, TOrigin>(
            failureBucket,
            entered =>
                Task.FromResult<IReachedValue<TOrigin>>(
                    new AsReachedValue<TOrigin>(entered, new NothingTaken())
                )
        )
    )
{ }
