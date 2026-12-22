using Eluvion.Misc;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class FromJsonTests
{
    [Fact]
    public async Task Yield_DeserializesInt() =>
        Assert.Equal(
            42,
            await new FromJson<int>("42")
                .Yield()
        );

    [Fact]
    public async Task Yield_DeserializesString() =>
        Assert.Equal(
            "hello",
            await new FromJson<string>("\"hello\"")
                .Yield()
        );

    [Fact]
    public async Task Yield_DeserializesList() =>
        Assert.Equal(
            3,
            (await new FromJson<List<int>>("[1,2,3]")
                .Yield()
            ).Count
        );

    [Fact]
    public async Task Yield_IsCaseInsensitive() =>
        Assert.Equal(
            42,
            (await new FromJson<Answer>("{\"VALUE\":42}")
                .Yield()
            ).Value
        );

    [Fact]
    public Task Yield_BreaksOnJsonNull() => Assert.ThrowsAsync<NullArrivedException>(() =>
        new FromJson<Answer>("null")
            .Yield()
    );
}
