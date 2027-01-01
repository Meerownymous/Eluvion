using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;

namespace Orders.Steps;

/// <summary>Placed, as the outcome of the order.</summary>
public sealed class OrderAsPlaced()
    : CraftEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(order => new Placed(order.OrderId));
