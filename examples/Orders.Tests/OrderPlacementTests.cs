using Eluvion.Effect;
using Eluvion.Pictures;
using Eluvion.Reversible;
using OneOf;
using Orders.Tests.Storage;
using Orders.UseCases;
using Xunit;

namespace Orders.Tests;

public sealed class OrderPlacementTests
{
    [Fact]
    public async Task SavesThePlacedOrder()
    {
        var orders = new RamOrders();
        using var picture = new Pictured("Saves the placed order");
        var orderId = (
            await new OrderPlacement(
                new("Tea", 2),
                orders,
                new RamStock("Tea", 5),
                new AsEffect<ReversalFailure<Order>>(_ => { })
            ).Yield()
        ).Match(
            placed => placed.OrderId,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        Assert.Equal<OneOf<Order, NoSuchOrder>>(
            new Order(orderId, "Tea", 2),
            await orders.Order(orderId)
        );
    }

    [Fact]
    public async Task ReservesTheGoods()
    {
        var stock = new RamStock("Tea", 5);
        using var picture = new Pictured("Reserves the goods");
        await new OrderPlacement(
            new("Tea", 2),
            new RamOrders(),
            stock,
            new AsEffect<ReversalFailure<Order>>(_ => { })
        ).Yield();
        Assert.Equal(
            3,
            await stock.Available("Tea")
        );
    }

    [Fact]
    public async Task RefusesAnOrderOfNoPiece()
    {
        using var picture =
            new Pictured("Refuses an order of no piece");
        Assert.True(
            (await new OrderPlacement(
                new("Tea", 0),
                new RamOrders(),
                new RamStock("Tea", 5),
                new AsEffect<ReversalFailure<Order>>(_ => { })
            ).Yield()
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task WritesNothingWhenRefused()
    {
        using var picture = new Pictured("Writes nothing when refused");
        Assert.Null(
            await Record.ExceptionAsync(() =>
                new OrderPlacement(
                    new("Tea", 0),
                    new UnreachableOrders(),
                    new RamStock("Tea", 5),
                    new AsEffect<ReversalFailure<Order>>(_ => { })
                ).Yield()
            )
        );
    }

    [Fact]
    public async Task RefusesMoreThanTheShelfHolds()
    {
        using var picture =
            new Pictured("Refuses more than the shelf holds");
        Assert.Equal<OneOf<Placed, Unacceptable, OutOfStock>>(
            new OutOfStock("Tea"),
            await new OrderPlacement(
                new("Tea", 6),
                new RamOrders(),
                new RamStock("Tea", 5),
                new AsEffect<ReversalFailure<Order>>(_ => { })
            ).Yield()
        );
    }

    [Fact]
    public async Task ReleasesTheGoodsWhereSavingFails()
    {
        var stock = new RamStock("Tea", 5);
        using var picture =
            new Pictured("Releases the goods where saving fails");
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new("Tea", 2),
                new UnreachableOrders(),
                stock,
                new AsEffect<ReversalFailure<Order>>(_ => { })
            ).Yield()
        );
        Assert.Equal(
            5,
            await stock.Available("Tea")
        );
    }

    [Fact]
    public async Task HandsAFailedWithdrawalToTheFailures()
    {
        var failures = new List<ReversalFailure<Order>>();
        using var picture =
            new Pictured("Hands a failed withdrawal to the failures");
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new("Tea", 2),
                new UnreachableOrders(),
                new RamStock("Tea", 5),
                new AsEffect<ReversalFailure<Order>>(failures.Add)
            ).Yield()
        );
        Assert.Single(failures);
    }
}
