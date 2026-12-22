using Eluvion.Pictures.Tool;
using Tonga.Text;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UnindentedTests
{
    [Fact]
    public void LeavesATextWithoutWordsAsItStands() =>
        Assert.Equal(
            "  \n    ",
            new Unindented(
                new AsText("  \n    ")
            ).Str()
        );
}
