using Eluvion.Craft;
using OneOf;

namespace Orders.Steps;

/// <summary>The order as the outcome Placed.</summary>
public sealed class OrderAsPlaced()
    : CraftEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        order => new Placed(order.OrderId)
    );
