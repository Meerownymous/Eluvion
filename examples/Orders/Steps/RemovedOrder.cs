using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The order removed from the orders.</summary>
public sealed class RemovedOrder(IOrders orders)
    : EffectEnvelope<Order>(
        order => orders.Remove(order.OrderId)
    );
