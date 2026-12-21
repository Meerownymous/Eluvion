using Eluvion.Effect;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>The pieces of the order reserved in the stock.</summary>
public sealed class ReservedPieces(IStock stock)
    : EffectEnvelope<Order>(
        order => stock.Reserve(order)
    );
