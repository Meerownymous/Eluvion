using Eluvion;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
using Orders.Storage;

namespace Orders.UseCases;

/// <summary>The order a wish asks for, placed or refused.</summary>
public sealed class OrderPlacement(
    OrderPlacement.Wish wish,
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failureBucket
) : UseCaseEnvelope<OneOf<Placed, Unacceptable, OutOfStock>>(
    wish.AsSeed()
        .Craft(new WishAsOrder())
        .VerifiedAgainst(
            new EmptyOrder(),
            new ShortStock(stock)
        ).Reversible(failureBucket)
        .Effect(
            new ReservedPieces(stock),
            new ReleasedPieces(stock)
        ).Effect(
            new InOrders(orders),
            new RemovedOrder(orders)
        ).Settled()
        .Craft(new OrderAsPlaced())
)
{
    /// <summary>A wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
