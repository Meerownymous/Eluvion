using Eluvion.Fact;

namespace Eluvion.Craft;

/// <summary>A craft whose outcome holds what the given craft makes, or a case made from the exception it throws.</summary>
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
        // HttpClient throws its timeout as a cancellation, with the TimeoutException inside.
#pragma warning disable STRICT1022
        catch (OperationCanceledException cancellation) when (
            new IsCalledOff()
                .Holds(cancellation) is false
            && cancellation.InnerException is TException timeout
        )
#pragma warning restore STRICT1022
        {
            outcome = failureAsOutcome(timeout);
        }
        return outcome;
    }
}
