using Eluvion.Craft;
using OneOf;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>Order with this id, or NoSuchOrder.</summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        (orderId, cancel) => orders.Order(orderId, cancel)
    );
