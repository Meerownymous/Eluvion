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
        await new Reported<TOrigin>(failureEffect)
            .Act(
                new ReversalFailure<TOrigin>(origin, cause)
            );
    }
})
{ }
