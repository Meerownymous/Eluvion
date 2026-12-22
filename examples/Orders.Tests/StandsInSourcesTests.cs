using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class StandsInSourcesTests
{
    [Fact]
    public void HoldsForABlockBrokenWhereTheSourceIsNot() =>
        Assert.True(
            new StandsInSources(["var placed = new Placement(orders, stock);"])
                .Holds("var placed = new Placement(\norders,\nstock\n);")
        );

    [Fact]
    public void FailsForABlockWithAnotherToken() =>
        Assert.False(
            new StandsInSources(["var placed = new Placement(orders, stock);"])
                .Holds("var placed = new Placement(orders, store);")
        );
}
