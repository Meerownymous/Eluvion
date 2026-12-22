using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class BareClassNameTests
{
    [Theory]
    [InlineData("PostTagging.Wish", "Wish")]
    [InlineData("PostTagging.Wish?", "Wish?")]
    [InlineData("Apia.Tag[]", "Tag[]")]
    [InlineData("Apia.Tag?[]", "Tag?[]")]
    [InlineData("IReadOnlyList<Tag>?", "IReadOnlyList")]
    [InlineData("IReadOnlyList<Apia.Tag>[]", "IReadOnlyList")]
    public void LeavesOutTheNamespaceAndTheArguments(string className, string bare) =>
        Assert.Equal(
            bare,
            new BareClassName(className)
                .Str()
        );
}
