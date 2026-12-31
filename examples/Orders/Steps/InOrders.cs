using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>Effect that saves the order.</summary>
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(
        (order, cancel) => orders.Save(order, cancel)
    );
