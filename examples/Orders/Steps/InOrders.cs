using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The order saved.</summary>
public sealed class InOrders(IOrders orders)
    : EffectEnvelope<Order>(
        order => orders.Save(order)
    );
