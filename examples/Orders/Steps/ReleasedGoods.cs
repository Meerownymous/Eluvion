using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The goods of the order released.</summary>
public sealed class ReleasedGoods(IStock stock)
    : EffectEnvelope<Order>(
        order => stock.Release(order.OrderId)
    );
