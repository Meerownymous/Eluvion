using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Fact;

public sealed class FactEnvelopeTests
{
    [Fact]
    public void HoldsWhereTheWrappedFactDoes() =>
        Assert.True(
            new Above(3)
                .Holds(4)
        );

    [Fact]
    public void DoesNotHoldWhereTheWrappedFactDoesNot() =>
        Assert.False(
            new Above(3)
                .Holds(3)
        );

    [Fact]
    public void DescribesItselfAsTheWrappedFactDoes() =>
        Assert.Equal(
            "above 3",
            new Above(3)
                .Description()
        );
}
