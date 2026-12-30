using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>Effect that removes the order.</summary>
public sealed class RemovedOrder(IOrders orders)
    : EffectEnvelope<Order>(order => orders.Remove(order.OrderId));
