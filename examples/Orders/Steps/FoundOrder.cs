using Eluvion.Craft;
using OneOf;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The order found under the id, or NoSuchOrder.</summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        orderId => orders.Order(orderId)
    );
