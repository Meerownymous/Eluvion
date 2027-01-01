using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
using Orders.Storage;
using Tonga;

namespace Orders.UseCases;

/// <summary>Pieces of the order with this id.</summary>
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<OrderById.Wish, OneOf<OrderById.OrderedPieces, NoSuchOrder>>(seed =>
        seed
            .Craft(new FoundOrder(orders))
    )
{
    /// <summary>Wish to see an order again.</summary>
    public sealed record Wish(Guid OrderId);

    /// <summary>Pieces of one product that were ordered.</summary>
    public sealed record OrderedPieces(string Product, int Count);
}
