using Eluvion.Misc;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class TextMorphTests
{
    [Fact]
    public void ImplicitFromString_CanBePassedDirectly() =>
        Assert.Equal(
            42,
            new DeserializedScalar<int>("42")
                .Value()
        );

    [Fact]
    public void ImplicitFromStream_CanBePassedDirectly()
    {
        using var stream = new MemoryStream("42"u8.ToArray());
        Assert.Equal(
            42,
            new DeserializedScalar<int>(stream)
                .Value()
        );
    }
}
