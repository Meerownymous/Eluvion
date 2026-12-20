namespace Eluvion.Reversible;

/// <summary>A section made from the given failure effect, which its failed reversals are reported to.</summary>
public sealed class AsReversible<TOrigin>(IEffect<ReversalFailure<TOrigin>> failureEffect)
    : ReversibleEnvelope<TOrigin, TOrigin>(
        new GatheredReversible<TOrigin, TOrigin>(
            failureEffect,
            entered =>
                Task.FromResult<IReachedValue<TOrigin>>(
                    new AsReachedValue<TOrigin>(entered, new NothingTaken())
                )
        )
    )
{ }
