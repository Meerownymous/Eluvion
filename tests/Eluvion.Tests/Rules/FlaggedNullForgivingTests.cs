using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedNullForgivingTests
{
    [Fact]
    public async Task ReportsElv18ForNullForgiving() =>
        Assert.Equal<string>(
            ["ELV18"],
            await new Diagnosed(
                new FlaggedNullForgiving(),
                "class Used { string Text(string? given) => given!; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAnInequality() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedNullForgiving(),
                "class Used { bool Differs(string given, string other) => given != other; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForALogicalNot() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedNullForgiving(),
                "class Used { bool Inverted(bool given) => !given; }"
            )
                .Yield()
        );
}
