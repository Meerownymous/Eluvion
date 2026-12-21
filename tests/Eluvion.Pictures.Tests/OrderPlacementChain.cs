using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of an order placement whose refusals, reversible writes and outcome stand flat in one chain.</summary>
public sealed class OrderPlacementChain() : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChains(
            [
                CSharpSyntaxTree.ParseText(
                    """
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
                    """
                )
            ],
            new SourceClassDocs([])
        )["OrderPlacement"]
    )
);
