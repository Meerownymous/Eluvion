using Eluvion.Craft;
using OneOf;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The order saved under the id, or NoSuchOrder.</summary>
public sealed class SavedOrder(IOrders orders)
    : CraftEnvelope<Guid, OneOf<Order, NoSuchOrder>>(
        orderId => orders.Order(orderId)
    );
