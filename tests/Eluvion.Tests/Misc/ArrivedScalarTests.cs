using Eluvion.Misc;
using Xunit;

namespace Eluvion.Tests.Misc;

public sealed class ArrivedScalarTests
{
    [Fact]
    public void Value_HandsOnWhatIsThere() =>
        Assert.Equal(
            "hello",
            new ArrivedScalar<string>(() => "hello")
                .Value()
        );

    [Fact]
    public void Value_BreaksWhenNullArrived() => Assert.Throws<NullArrivedException>(() =>
        new ArrivedScalar<string>(() => null)
            .Value()
    );
}
