using Eluvion;
using Eluvion.Reversible;
using Eluvion.Seed;
using OneOf;
using Orders.Steps;
using Orders.Storage;

namespace Orders.UseCases;

/// <summary>The order a wish asks for, placed or refused.</summary>
public sealed class OrderPlacement(
    OrderPlacement.Wish wish,
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failures
) : SeedEnvelope<OneOf<Placed, Unacceptable, OutOfStock>>(
    new WishedOrder(wish)
        .VerifiedAgainst(
            new EmptyOrder(),
            new ShortStock(stock)
        ).Craft(
            new BookedOrder(orders, stock, failures)
        ).Craft(
            new OrderAsPlaced()
        )
)
{
    /// <summary>A wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
