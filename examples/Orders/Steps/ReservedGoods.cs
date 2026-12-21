using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The goods of the order reserved.</summary>
public sealed class ReservedGoods(IStock stock)
    : EffectEnvelope<Order>(
        order => stock.Reserve(order)
    );
