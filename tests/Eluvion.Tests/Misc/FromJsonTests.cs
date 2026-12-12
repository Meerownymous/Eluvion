using Eluvion.Misc;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class FromJsonTests
{
    [Fact]
    public void Value_DeserializesInt() =>
        Assert.Equal(
            42,
            new DeserializedJson<int>("42")
                .Value()
        );

    [Fact]
    public void Value_DeserializesString() =>
        Assert.Equal(
            "hello",
            new DeserializedJson<string>("\"hello\"")
                .Value()
        );

    [Fact]
    public void Value_DeserializesList() =>
        Assert.Equal(
            3,
            new DeserializedJson<List<int>>("[1,2,3]")
                .Value().Count
        );

    [Fact]
    public void Value_IsCaseInsensitive() =>
        Assert.Equal(
            42,
            new DeserializedJson<TheAnswer>("{\"VALUE\":42}")
                .Value().Value
        );

    [Fact]
    public void Value_BreaksOnJsonNull() => Assert.Throws<NullArrivedException>(() =>
        new DeserializedJson<TheAnswer>("null")
            .Value()
    );
}

file record TheAnswer(int Value);
