using Eluvion.Effect;
using Eluvion.Extend;
using Eluvion.Pictures;
using Eluvion.Reversible;
using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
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
        var orderId = (
            await new OrderPlacement(
                orders,
                new TeaStock(),
                new IgnoredFailures()
            ).Pictured("Saves the placed order")
                .Yield(new("Tea", 2))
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
        await new OrderPlacement(
            new RamOrders(),
            stock,
            new IgnoredFailures()
        ).Pictured("Reserves the pieces of the order")
            .Yield(new("Tea", 2));
        Assert.Equal(
            3,
            await stock.Available("Tea")
        );
    }

    [Fact]
    public async Task RefusesAnOrderOfNoPiece() =>
        Assert.True(
            (
                await new OrderPlacement(
                    new RamOrders(),
                    new TeaStock(),
                    new IgnoredFailures()
                ).Pictured("Refuses an order of no piece")
                    .Yield(new("Tea", 0))
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
        );

    [Fact]
    public async Task WritesNothingWhenUnacceptable() =>
        Assert.Null(
            await Record.ExceptionAsync(() =>
                new OrderPlacement(
                    new UnreachableOrders(),
                    new ReadOnlyStock(new TeaStock()),
                    new IgnoredFailures()
                ).Pictured("Writes nothing when unacceptable")
                    .Yield(new("Tea", 0))
            )
        );

    [Fact]
    public async Task RefusesMorePiecesThanTheStockHas() =>
        Assert.Equal<OneOf<Placed, Unacceptable, OutOfStock>>(
            new OutOfStock("Tea"),
            await new OrderPlacement(
                new RamOrders(),
                new TeaStock(),
                new IgnoredFailures()
            ).Pictured("Refuses more pieces than the stock has")
                .Yield(new("Tea", 6))
        );

    [Fact]
    public async Task WritesNothingWhenOutOfStock() =>
        Assert.Null(
            await Record.ExceptionAsync(() =>
                new OrderPlacement(
                    new UnreachableOrders(),
                    new ReadOnlyStock(new TeaStock()),
                    new IgnoredFailures()
                ).Pictured("Writes nothing when out of stock")
                    .Yield(new("Tea", 6))
            )
        );

    [Fact]
    public async Task ReleasesThePiecesWhereSavingFails()
    {
        var stock = new TeaStock();
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new UnreachableOrders(),
                stock,
                new IgnoredFailures()
            ).Pictured("Releases the pieces where saving fails")
                .Yield(new("Tea", 2))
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
        await Record.ExceptionAsync(() =>
            new OrderPlacement(
                new UnreachableOrders(),
                new TeaStock(),
                new AsEffect<ReversalFailure<Order>>(failures.Add)
            ).Pictured("Hands a failed removal to the failures")
                .Yield(new("Tea", 2))
        );
        Assert.Single(failures);
    }

    [Fact]
    public async Task RecordsEachWriteOfItsChain()
    {
        var passages = new List<Passage>();
        await new OrderPlacement(
            new RamOrders(),
            new TeaStock(),
            new IgnoredFailures()
        ).Extended(
            new RecordedSteps(
                new ListRecording(passages)
            )
        ).Yield(new("Tea", 2));
        Assert.Equal(
            [typeof(ReservedPieces), typeof(InOrders)],
            passages.Where(passage => passage.Deed == Deed.Acted)
                .Select(passage => passage.Step)
        );
    }
}
