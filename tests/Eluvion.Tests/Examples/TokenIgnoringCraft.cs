using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>The given craft, which runs even if the token is cancelled.</summary>
public sealed class TokenIgnoringCraft<TIn, TOut>(ICraft<TIn, TOut> craft)
    : CraftEnvelope<TIn, TOut>(craft), ICraft<TIn, TOut>
{
    Task<TOut> ICraft<TIn, TOut>.Yield(TIn value, CancellationToken cancel) => Yield(value);
}
