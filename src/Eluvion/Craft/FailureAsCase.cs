namespace Eluvion.Craft;

/// <summary>Craft with the result of the given craft as its outcome, or a case made from the exception it throws.</summary>
public sealed class FailureAsCase<TIn, TOut, TException, TOutcome>(
    ICraft<TIn, TOut> craft,
    Func<TOut, TOutcome> craftedAsOutcome,
    Func<TException, TOutcome> failureAsOutcome
) : CraftEnvelope<TIn, TOutcome>(value => Crafted(craft, craftedAsOutcome, failureAsOutcome, value))
    where TException : Exception
{
    private static async Task<TOutcome> Crafted(
        ICraft<TIn, TOut> craft,
        Func<TOut, TOutcome> craftedAsOutcome,
        Func<TException, TOutcome> failureAsOutcome,
        TIn value
    )
    {
        TOutcome outcome;
        try
        {
            outcome = craftedAsOutcome(
                await craft.Yield(value)
            );
        }
        catch (TException failure)
        {
            outcome = failureAsOutcome(failure);
        }
        return outcome;
    }
}
