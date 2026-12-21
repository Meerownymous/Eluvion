using Eluvion.Effect;
using Eluvion.Reversible;

namespace Orders.Tests;

/// <summary>The failures of a reversal of an order, each ignored.</summary>
public sealed class IgnoredFailures()
    : EffectEnvelope<ReversalFailure<Order>>(
        _ => Task.CompletedTask
    );
