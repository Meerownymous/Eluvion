using Eluvion.Pictures.Tool;
using Xunit;

namespace Orders.Tests;

public sealed class ResourceTextsTests
{
    [Fact]
    public void KeepsTheTestsOutOfTheSources() =>
        Assert.DoesNotContain(
            new ResourceTexts("Sources", typeof(ResourceTextsTests)),
            text => text.Contains("namespace Orders.Tests")
        );
}
