using Eluvion.Effect;
using Eluvion.Reversible;

namespace Orders.Tests;

/// <summary>Effect that ignores every failed reversal of an order.</summary>
public sealed class IgnoredFailures()
    : EffectEnvelope<ReversalFailure<Order>>(_ => Task.CompletedTask);
