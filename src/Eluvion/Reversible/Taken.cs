using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>A reversal bound to the value it takes back, which reports its own failure.</summary>
public sealed class Taken<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureBucket,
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
        await new Reported(failureBucket)
            .Act(
                new ReversalFailure<TOrigin>(origin, cause)
            );
    }
})
{
    /// <summary>A failure bucket that keeps its own failure from raising.</summary>
    private sealed class Reported(IEffect<ReversalFailure<TOrigin>> failureBucket)
        : EffectEnvelope<ReversalFailure<TOrigin>>(async failure =>
        {
            try
            {
                await failureBucket.Act(failure);
            }
            catch
            {
                // the failure bucket is the last route a failed reversal has; there is none behind it
            }
        });
}
