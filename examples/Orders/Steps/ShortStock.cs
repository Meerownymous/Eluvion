using Eluvion.Craft;
using OneOf;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>
/// OutOfStock, where the shelf holds fewer pieces than the order asks.
/// </summary>
public sealed class ShortStock(IStock stock)
    : CaseEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        async order =>
            await stock.Available(order.Product) < order.Count,
        order => new OutOfStock(order.Product)
    );
