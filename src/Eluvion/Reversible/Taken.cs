using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>Reversal for one particular value, which reports its own failure.</summary>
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
            .Act(new ReversalFailure<TOrigin>(origin, cause));
    }
})
{
    /// <summary>Failure bucket that ignores its own failures.</summary>
    private sealed class Reported(IEffect<ReversalFailure<TOrigin>> failureBucket)
        : EffectEnvelope<ReversalFailure<TOrigin>>(async failure =>
        {
            try
            {
                await failureBucket.Act(failure);
            }
            catch
            {
            }
        });
}
