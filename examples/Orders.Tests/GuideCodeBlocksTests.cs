using Eluvion.Pictures.Tool;
using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class GuideCodeBlocksTests
{
    [Theory]
    [ClassData(typeof(GuideCodeBlocks))]
    public void StandsInTheSources(string block) =>
        Assert.True(
            new StandsInSources(new ResourceTexts("Orders"))
                .Holds(block)
        );
}
