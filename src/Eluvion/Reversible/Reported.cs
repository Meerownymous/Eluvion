using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A failure effect whose own failure is kept, so that an unwind always runs to its end.</summary>
internal sealed class Reported<T>(IEffect<ReversalFailure<T>> failureEffect)
    : EffectEnvelope<ReversalFailure<T>>(async failure =>
    {
        try
        {
            await failureEffect.Fire(failure);
        }
        catch
        {
            // the failure effect is the last route a failed reversal has; there is none behind it
        }
    })
{ }
