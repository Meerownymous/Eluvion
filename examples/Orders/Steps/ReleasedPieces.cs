using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The pieces of the order released in the stock.</summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(
        order => stock.Release(order.OrderId)
    );
