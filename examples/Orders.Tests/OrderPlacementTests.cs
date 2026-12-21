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
                new TeaStock(),
                new IgnoredFailures()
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
    public async Task ReservesThePiecesOfTheOrder()
    {
        var stock = new TeaStock();
        using var picture =
            new Pictured("Reserves the pieces of the order");
        await new OrderPlacement(
            new("Tea", 2),
            new RamOrders(),
            stock,
            new IgnoredFailures()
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
                new TeaStock(),
                new IgnoredFailures()
            ).Yield()
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task WritesNothingWhenUnacceptable()
    {
        using var picture =
            new Pictured("Writes nothing when unacceptable");
        Assert.Null(
            await Record.ExceptionAsync(() =>
                new OrderPlacement(
                    new("Tea", 0),
                    new UnreachableOrders(),
                    new ReadOnlyStock(new TeaStock()),
                    new IgnoredFailures()
                ).Yield()
            )
        );
    }

    [Fact]
    public async Task RefusesMorePiecesThanTheStockHas()
    {
        using var picture =
            new Pictured("Refuses more pieces than the stock has");
        Assert.Equal<OneOf<Placed, Unacceptable, OutOfStock>>(
            new OutOfStock("Tea"),
            await new OrderPlacement(
                new("Tea", 6),
                new RamOrders(),
                new TeaStock(),
                new IgnoredFailures()
            ).Yield()
        );
    }

    [Fact]
    public async Task WritesNothingWhenOutOfStock()
    {
        using var picture =
            new Pictured("Writes nothing when out of stock");
        Assert.Null(
            await Record.ExceptionAsync(() =>
                new OrderPlacement(
                    new("Tea", 6),
                    new UnreachableOrders(),
                    new ReadOnlyStock(new TeaStock()),
                    new IgnoredFailures()
                ).Yield()
            )
        );
    }

    [Fact]
    public async Task ReleasesThePiecesWhereSavingFails()
    {
        var stock = new TeaStock();
        using var picture =
            new Pictured("Releases the pieces where saving fails");
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new("Tea", 2),
                new UnreachableOrders(),
                stock,
                new IgnoredFailures()
            ).Yield()
        );
        Assert.Equal(
            5,
            await stock.Available("Tea")
        );
    }

    [Fact]
    public async Task HandsAFailedRemovalToTheFailures()
    {
        var failures = new List<ReversalFailure<Order>>();
        using var picture =
            new Pictured("Hands a failed removal to the failures");
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new("Tea", 2),
                new UnreachableOrders(),
                new TeaStock(),
                new AsEffect<ReversalFailure<Order>>(failures.Add)
            ).Yield()
        );
        Assert.Single(failures);
    }
}
