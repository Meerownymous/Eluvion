using Eluvion.Pictures.Tool;
using Tonga.Text;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class OutdentedTextTests
{
    [Fact]
    public void LeavesATextWithoutWordsAsItStands() =>
        Assert.Equal(
            "  \n    ",
            new OutdentedText(
                new AsText("  \n    ")
            ).Str()
        );
}
