using Eluvion.Pictures;
using OneOf;
using Orders.Tests.Storage;
using Orders.UseCases;
using Xunit;

namespace Orders.Tests;

public sealed class OrderByIdTests
{
    [Fact]
    public async Task ReadsTheSavedOrder()
    {
        var order = new Order(Guid.NewGuid(), "Tea", 2);
        var orders = new RamOrders();
        await orders.Save(order);
        using var picture = new Pictured("Reads the saved order");
        Assert.Equal<OneOf<Order, NoSuchOrder>>(
            order,
            await new OrderById(order.OrderId, orders)
                .Yield()
        );
    }

    [Fact]
    public async Task AnswersNoSuchOrderForAnUnknownId()
    {
        var orderId = Guid.NewGuid();
        using var picture =
            new Pictured("Answers NoSuchOrder for an unknown id");
        Assert.Equal<OneOf<Order, NoSuchOrder>>(
            new NoSuchOrder(orderId),
            await new OrderById(orderId, new RamOrders())
                .Yield()
        );
    }
}
