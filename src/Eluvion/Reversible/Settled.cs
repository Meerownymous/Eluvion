using Eluvion.Craft;

namespace Eluvion.Reversible;

/// <summary>A finished section, as a craft from the value the section is entered with.</summary>
internal sealed class Settled<TOrigin, T>(
    IEffect<ReversalFailure<TOrigin>> failureEffect,
    Func<TOrigin, Ledger, Task<T>> forward
) : CraftEnvelope<TOrigin, T>(async origin =>
{
    var ledger = new Ledger();
    var reported = new Reported<TOrigin>(failureEffect);
    try
    {
        return await forward(origin, ledger);
    }
    catch
    {
        foreach (var reversal in ledger.Mirrored())
            try
            {
                await reversal();
            }
            catch (Exception cause)
            {
                await reported.Fire(new ReversalFailure<TOrigin>(origin, cause));
            }
        throw;
    }
})
{ }
