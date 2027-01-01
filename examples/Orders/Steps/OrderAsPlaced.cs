using Eluvion.Craft;
using OneOf;
using Orders.UseCases;
using Replycate;

namespace Orders.Steps;

/// <summary>Placed, as the outcome of the order.</summary>
public sealed class OrderAsPlaced()
    : CraftEnvelope<Order, OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>(order => new OrderPlacement.Placed(order.OrderId));
