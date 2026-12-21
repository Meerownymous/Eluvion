using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The order removed again.</summary>
public sealed class WithdrawnOrder(IOrders orders)
    : EffectEnvelope<Order>(
        order => orders.Remove(order.OrderId)
    );
