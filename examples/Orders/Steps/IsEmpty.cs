using Eluvion.Fact;

namespace Orders.Steps;

/// <summary>Whether an order has no pieces.</summary>
public sealed class IsEmpty()
    : FactEnvelope<Order>(order => order.Count < 1, nameof(IsEmpty));
