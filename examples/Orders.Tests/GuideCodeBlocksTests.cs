using Eluvion.Pictures.Tool;
using Orders.Tests.Readme;
using Tonga.Enumerable;
using Xunit;

namespace Orders.Tests;

public sealed class GuideCodeBlocksTests
{
    [Theory]
    [ClassData(typeof(GuideCodeBlocks))]
    public void StandsInTheSources(string block) =>
        Assert.True(
            new StandsInSources(
                new Joined<string>(
                    new ResourceTexts("Sources", typeof(GuideCodeBlocksTests)),
                    new ResourceTexts("Tests", typeof(GuideCodeBlocksTests))
                )
            ).Holds(block)
        );
}
