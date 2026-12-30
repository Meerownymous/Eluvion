using Eluvion.Craft;
using OneOf;
using Orders.Storage;
using Tonga;

namespace Orders.Steps;

/// <summary>
/// OutOfStock if the stock has fewer pieces than the order asks
/// for.
/// </summary>
public sealed class ShortStock(IStock stock)
    : CraftEnvelope<Order, IOptional<OneOf<Placed, Unacceptable, OutOfStock>>>(
        new ConditionalCraft<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
            async order =>
                await stock.Available(order.Product) < order.Count,
            order => new OutOfStock(order.Product)
        )
    );
