using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Chain of an order placement, with its refusals, reversible writes and outcome in one chain without nesting.</summary>
public sealed class OrderPlacementChain() : SeedEnvelope<Chain>(
    new ReadChain("OrderPlacement", USE_CASE)
)
{
    private const string USE_CASE = """
        public sealed class OrderPlacement(IOrders orders, IStock stock, IEffect<ReversalFailure<Order>> failureBucket)
            : UseCaseEnvelope<OrderPlacement.Wish, OneOf<Placed, Unacceptable, OutOfStock>>(seed =>
                seed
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
            );
        """;
}
