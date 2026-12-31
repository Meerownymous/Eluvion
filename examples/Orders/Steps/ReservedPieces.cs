using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>
/// Effect that reserves the pieces of the order in the stock.
/// </summary>
public sealed class ReservedPieces(IStock stock)
    : EffectEnvelope<Order>(
        (order, cancel) => stock.Reserve(order, cancel)
    );
