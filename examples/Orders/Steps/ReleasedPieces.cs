using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>
/// Effect that releases the pieces of the order in the stock.
/// </summary>
public sealed class ReleasedPieces(IStock stock)
    : EffectEnvelope<Order>(order => stock.Release(order.OrderId));
