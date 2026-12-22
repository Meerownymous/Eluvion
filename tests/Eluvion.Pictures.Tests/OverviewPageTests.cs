using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class OverviewPageTests
{
    [Fact]
    public void FillsTheTemplateThatTravelsInsideTheTool() =>
        Assert.Contains(
            "<title>Orders &amp; stock</title>",
            new OverviewPage("Orders & stock", [])
                .Html()
        );
}
