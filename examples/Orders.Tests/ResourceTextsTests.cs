using Eluvion.Pictures.Tool;
using Xunit;

namespace Orders.Tests;

public sealed class ResourceTextsTests
{
    [Fact]
    public void HoldsTheSourcesOfOrders() =>
        Assert.Contains(
            new ResourceTexts("Sources"),
            text => text.Contains("namespace Orders.UseCases;")
        );

    [Fact]
    public void KeepsTheTestsOutOfTheSources() =>
        Assert.DoesNotContain(
            new ResourceTexts("Sources"),
            text => text.Contains("namespace Orders.Tests")
        );
}
