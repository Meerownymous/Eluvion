using Eluvion.Fact;

namespace Orders.Steps;

/// <summary>The fact that an order is empty, of no piece.</summary>
public sealed class IsEmpty()
    : FactEnvelope<Order>(
        order => order.Count < 1,
        nameof(IsEmpty)
    );
