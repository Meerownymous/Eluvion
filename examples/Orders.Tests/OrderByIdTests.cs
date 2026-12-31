using Eluvion.Pictures;
using Eluvion.UseCase;
using OneOf;
using Orders.Tests.Storage;
using Orders.UseCases;
using Xunit;

namespace Orders.Tests;

public sealed class OrderByIdTests
{
    [Fact]
    public async Task FindsTheSavedOrder()
    {
        var order = new Order(Guid.NewGuid(), "Tea", 2);
        var orders = new RamOrders();
        await orders.Save(order);
        Assert.Equal<OneOf<Order, NoSuchOrder>>(
            order,
            await new OrderById(orders)
                .Pictured("Finds the saved order")
                .Yield(order.OrderId)
        );
    }

    [Fact]
    public async Task AnswersNoSuchOrderForAnUnknownId()
    {
        var orderId = Guid.NewGuid();
        Assert.Equal<OneOf<Order, NoSuchOrder>>(
            new NoSuchOrder(orderId),
            await new OrderById(new RamOrders())
                .Pictured("Answers NoSuchOrder for an unknown id")
                .Yield(orderId)
        );
    }

    [Fact]
    public async Task GivesTheOrdersTheTokenOfTheRun()
    {
        using var source = new CancellationTokenSource();
        var run = new OrderById(new UnansweringOrders())
            .Yield(Guid.NewGuid(), source.Token);
        await source.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
    }
}
