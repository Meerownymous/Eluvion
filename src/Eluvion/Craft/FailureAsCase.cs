namespace Eluvion.Craft;

/// <summary>Craft with the result of the given craft as its outcome, or a case made from the exception it throws.</summary>
public sealed class FailureAsCase<TIn, TOut, TException, TOutcome>(
    ICraft<TIn, TOut> craft,
    Func<TOut, TOutcome> craftedAsOutcome,
    Func<TException, TOutcome> failureAsOutcome
) : CraftEnvelope<TIn, TOutcome>((value, cancel) =>
    Crafted(craft, craftedAsOutcome, failureAsOutcome, value, cancel)
)
    where TException : Exception
{
    private static async Task<TOutcome> Crafted(
        ICraft<TIn, TOut> craft,
        Func<TOut, TOutcome> craftedAsOutcome,
        Func<TException, TOutcome> failureAsOutcome,
        TIn value,
        CancellationToken cancel
    )
    {
        TOutcome outcome;
        try
        {
            outcome = craftedAsOutcome(
                await craft.Yield(value, cancel)
            );
        }
        catch (TException failure)
        {
            cancel.ThrowIfCancellationRequested();
            outcome = failureAsOutcome(failure);
        }
        return outcome;
    }
}
