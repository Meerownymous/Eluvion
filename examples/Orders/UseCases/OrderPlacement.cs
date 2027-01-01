using Eluvion;
using Eluvion.Refusal;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
using Orders.Storage;
using Tonga;

namespace Orders.UseCases;

/// <summary>Use case that places the order that a wish asks for, or refuses it.</summary>
public sealed class OrderPlacement(
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failureBucket
) : UseCaseEnvelope<OrderPlacement.Wish, OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>(seed =>
    seed
        .Craft(new WishAsOrder())
        .VerifiedAgainst(new EmptyOrder(), new ShortStock(stock))
        .Reversible(failureBucket)
        .Effect(new ReservedPieces(stock), new ReleasedPieces(stock))
        .Effect(new InOrders(orders), new RemovedOrder(orders))
        .Settled()
        .Craft(new OrderAsPlaced())
)
{
    /// <summary>Wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);

    /// <summary>Outcome when the order is placed.</summary>
    public sealed record Placed(Guid OrderId);
}
