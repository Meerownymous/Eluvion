using Eluvion.Fact;
using Xunit;

namespace Eluvion.Tests.Fact;

public sealed class AsFactTests
{
    [Fact]
    public void HoldsWhereItsFunctionDoes() =>
        Assert.True(
            new AsFact<int>(number => number > 0, "positive")
                .Holds(1)
        );

    [Fact]
    public void DoesNotHoldWhereItsFunctionDoesNot() =>
        Assert.False(
            new AsFact<int>(number => number > 0, "positive")
                .Holds(0)
        );

    [Fact]
    public void DescribesItselfByTheGivenText() =>
        Assert.Equal(
            "positive",
            new AsFact<int>(number => number > 0, "positive")
                .Description()
        );

    [Fact]
    public void DescribesItselfByItsOwnClassNameWhereNoTextIsGiven() =>
        Assert.Equal(
            "AsFact",
            new AsFact<int>(number => number > 0)
                .Description()
        );
}
