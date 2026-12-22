using System.Text.Json;
using Eluvion.Misc;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class ArrivedTests
{
    [Fact]
    public void Value_HandsOnWhatIsThere() =>
        Assert.Equal(
            "hello",
            new Arrived<string>(() => "hello")
                .Value()
        );

    [Fact]
    public void Value_BreaksWhenNullArrived() => Assert.Throws<NullArrivedException>(() =>
        new Arrived<string>(() => JsonSerializer.Deserialize<string>("null"))
            .Value()
    );
}
