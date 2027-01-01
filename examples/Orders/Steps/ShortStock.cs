using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Orders.Storage;
using Orders.UseCases;
using Tonga;

namespace Orders.Steps;

/// <summary>
/// OutOfStock if the stock has fewer pieces than the order asks
/// for.
/// </summary>
public sealed class ShortStock(IStock stock)
    : CraftEnvelope<Order, IOptional<OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>>(
        new ConditionalCraft<Order, OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>(
            async (order, cancel) =>
                await stock.Available(order.Product, cancel)
                    < order.Count,
            order => new OutOfStock(order.Product)
        )
    );
