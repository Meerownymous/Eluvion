using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedCoalescingTests
{
    [Fact]
    public async Task ReportsElv17ForCoalescing() =>
        Assert.Equal<string>(
            ["ELV17"],
            await new Diagnosed(
                new FlaggedCoalescing(),
                "class Used { string Text(string? given) => given ?? \"none\"; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv17ForCoalescingAssignment() =>
        Assert.Equal<string>(
            ["ELV17"],
            await new Diagnosed(
                new FlaggedCoalescing(),
                "class Used { void Keep(ref string? held) { held ??= \"none\"; } }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingWhereNoCoalescingIsUsed() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCoalescing(),
                "class Used { string Text(string given) => given; }"
            )
                .Yield()
        );
}
