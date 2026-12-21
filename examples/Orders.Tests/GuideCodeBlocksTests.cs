using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class GuideCodeBlocksTests
{
    [Theory]
    [ClassData(typeof(GuideCodeBlocks))]
    public void StandsInTheSources(string block) =>
        Assert.Contains(
            new OrdersSources(),
            source => $"\n{source}\n".Contains($"\n{block}\n")
        );
}
