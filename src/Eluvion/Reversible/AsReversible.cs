namespace Eluvion.Reversible;

/// <summary>A section made from the given failure effect, which its failed reversals are reported to.</summary>
public sealed class AsReversible<TOrigin>(IEffect<ReversalFailure<TOrigin>> failureEffect)
    : ReversibleEnvelope<TOrigin, TOrigin>(
        new ReversibleSection<TOrigin, TOrigin>(
            failureEffect,
            entered =>
                Task.FromResult(
                    new Noted<TOrigin>(entered, new NothingTaken())
                )
        )
    )
{ }
