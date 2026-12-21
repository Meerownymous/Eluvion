using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class EndTextTests
{
    [Fact]
    public void TellsWhatCameOut() =>
        Assert.Equal(
            "Post",
            new EndText(
                new Picture("stores", [], "Creation", "Post")
            ).Text()
        );

    [Fact]
    public void TellsWhatEscaped() =>
        Assert.Equal(
            "IOException",
            new EndText(
                new Picture("breaks", [], "Creation", Escaped: "IOException")
            ).Text()
        );

    [Fact]
    public void IsEmptyWhereThePictureTellsNeither() =>
        Assert.Equal(
            "",
            new EndText(
                new Picture("asks", [], "Creation")
            ).Text()
        );
}
