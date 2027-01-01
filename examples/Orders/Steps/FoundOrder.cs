using Eluvion.Craft;
using OneOf;
using Orders.Storage;
using Orders.UseCases;

namespace Orders.Steps;

/// <summary>
/// Pieces of the order that the wish names, or NoSuchOrder.
/// </summary>
public sealed class FoundOrder(IOrders orders)
    : CraftEnvelope<OrderById.Wish, OneOf<OrderById.OrderedPieces, NoSuchOrder>>(async (wish, cancel) =>
        (
            await orders.Order(wish.OrderId, cancel)
        ).Match<OneOf<OrderById.OrderedPieces, NoSuchOrder>>(
            order => new OrderById.OrderedPieces(order.Product, order.Count),
            missing => missing
        )
    );
