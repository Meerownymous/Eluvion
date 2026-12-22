using Eluvion.Misc;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class DeserializedTests
{
    [Fact]
    public void Value_DeserializesInt() =>
        Assert.Equal(
            42,
            new Deserialized<int>("42")
                .Value()
        );

    [Fact]
    public void Value_DeserializesString() =>
        Assert.Equal(
            "hello",
            new Deserialized<string>("\"hello\"")
                .Value()
        );

    [Fact]
    public void Value_DeserializesList() =>
        Assert.Equal(
            3,
            new Deserialized<List<int>>("[1,2,3]")
                .Value().Count
        );

    [Fact]
    public void Value_IsCaseInsensitive() =>
        Assert.Equal(
            42,
            new Deserialized<Answer>("{\"VALUE\":42}")
                .Value().Value
        );

    [Fact]
    public void Value_BreaksOnJsonNull() => Assert.Throws<NullArrivedException>(() =>
        new Deserialized<Answer>("null")
            .Value()
    );
}
