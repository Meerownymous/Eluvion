using System.Text.Json;
using Eluvion.Misc;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class NoNullTests
{
    [Fact]
    public void Value_HandsOnWhatIsThere() =>
        Assert.Equal(
            "hello",
            new NoNull<string>(() => "hello")
                .Value()
        );

    [Fact]
    public void Value_BreaksWhenNullArrived() => Assert.Throws<NullArrivedException>(() =>
        new NoNull<string>(() => JsonSerializer.Deserialize<string>("null"))
            .Value()
    );
}
