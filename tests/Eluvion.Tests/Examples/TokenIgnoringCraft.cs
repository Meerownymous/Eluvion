using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that runs even if the token is cancelled, and notes each input in the given list.</summary>
public sealed class TokenIgnoringCraft<TIn, TOut>(IList<TIn> inputs, Func<TIn, TOut> inputAsOutput)
    : CraftEnvelope<TIn, TOut>((_, cancel) => Task.FromCanceled<TOut>(cancel)), ICraft<TIn, TOut>
{
    Task<TOut> ICraft<TIn, TOut>.Yield(TIn value, CancellationToken cancel)
    {
        inputs.Add(value);
        return Task.FromResult(
            inputAsOutput(value)
        );
    }
}
