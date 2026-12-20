using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>A reversal bound to the value it takes back, reporting its own failure instead of raising it.</summary>
public sealed class Taken<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureEffect,
    TOrigin origin,
    IEffect<T> reversal,
    T value
) : TriggerEnvelope(async () =>
{
    try
    {
        await reversal.Act(value);
    }
    catch (Exception cause)
    {
        await new Reported(failureEffect)
            .Act(
                new ReversalFailure<TOrigin>(origin, cause)
            );
    }
})
{
    /// <summary>A failure effect whose own failure is kept, so that an unwind always runs to its end.</summary>
    private sealed class Reported(IEffect<ReversalFailure<TOrigin>> failureEffect)
        : EffectEnvelope<ReversalFailure<TOrigin>>(async failure =>
        {
            try
            {
                await failureEffect.Act(failure);
            }
            catch
            {
                // the failure effect is the last route a failed reversal has; there is none behind it
            }
        });
}
