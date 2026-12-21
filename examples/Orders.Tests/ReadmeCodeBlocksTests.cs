using Orders.Tests.Readme;
using Xunit;

namespace Orders.Tests;

public sealed class ReadmeCodeBlocksTests
{
    [Theory]
    [ClassData(typeof(ReadmeCodeBlocks))]
    public void StandsInTheSources(string block) =>
        Assert.Contains(
            new OrdersSources(),
            source => $"\n{source}\n".Contains($"\n{block}\n")
        );
}
