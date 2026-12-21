using Eluvion;
using Eluvion.Craft;
using Eluvion.Reversible;
using Orders.Storage;

namespace Orders.Steps;

/// <summary>
/// The order, its goods reserved and itself saved, both taken back
/// where a step fails.
/// </summary>
public sealed class BookedOrder(
    IOrders orders,
    IStock stock,
    IEffect<ReversalFailure<Order>> failures
) : CraftEnvelope<Order, Order>(
    new AsReversible<Order>(failures)
        .Effect(
            new ReservedGoods(stock),
            new ReleasedGoods(stock)
        ).Effect(
            new InOrders(orders),
            new WithdrawnOrder(orders)
        ).Settled()
);
