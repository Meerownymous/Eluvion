using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class RunEndTests
{
    [Fact]
    public void TellsWhatCameOut() =>
        Assert.Equal(
            "Post",
            new RunEnd(new Picture("stores", [], "Creation", "Post"))
                .Str()
        );

    [Fact]
    public void TellsWhatEscaped() =>
        Assert.Equal(
            "IOException",
            new RunEnd(new Picture("breaks", [], "Creation", Escaped: "IOException"))
                .Str()
        );

    [Fact]
    public void IsEmptyWhereThePictureTellsNeither() =>
        Assert.Equal(
            "",
            new RunEnd(new Picture("asks", [], "Creation"))
                .Str()
        );
}
