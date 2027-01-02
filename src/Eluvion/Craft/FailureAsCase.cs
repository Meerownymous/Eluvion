namespace Eluvion.Craft;

/// <summary>Craft with the result of the given craft as its outcome, or a case made from the exception it throws.</summary>
public sealed class FailureAsCase<TIn, TOut, TException, TOutcome>(
    ICraft<TIn, TOut> craft,
    Func<TOut, TOutcome> craftedAsOutcome,
    Func<TException, TOutcome> failureAsOutcome
) : CraftEnvelope<TIn, TOutcome>(async (value, cancel) =>
{
    TOutcome outcome;
    try
    {
        outcome = craftedAsOutcome(
            await craft.Yield(value, cancel)
        );
    }
    catch (TException failure) when (cancel.IsCancellationRequested is false)
    {
        outcome = failureAsOutcome(failure);
    }
    return outcome;
})
    where TException : Exception
{ }
