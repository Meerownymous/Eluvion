using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedUnlevelParenthesisTests
{
    [Fact]
    public async Task ReportsElv20ForAParenthesisBehindTheLastArgument() =>
        Assert.Contains(
            "ELV20",
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public class Sum
                {
                    public int Value() => System.Math.Max(
                        1,
                        2);
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv20ForAParenthesisDeeperThanItsOpeningLine() =>
        Assert.Contains(
            "ELV20",
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public class Sum
                {
                    public int Value() => System.Math.Max(
                        1,
                        2
                        );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv20ForAParenthesisBehindTheLastParameter() =>
        Assert.Contains(
            "ELV20",
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public record Pair(
                    int Left,
                    int Right);
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAParenthesisLevelWithItsOpeningLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public class Sum
                {
                    public int Value() => System.Math.Max(
                        1,
                        2
                    );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAParenthesisBehindTheBraceOfALambdaBlock() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public class Work
                {
                    public System.Threading.Tasks.Task Done() => System.Threading.Tasks.Task.Run(() =>
                    {
                    });
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForTwoParenthesesClosingPairsOfOneLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                """
                public class Sum
                {
                    public int Value() => System.Math.Abs(System.Math.Max(
                        1,
                        2
                    ));
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAPairOnOneLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedUnlevelParenthesis(),
                "public record Pair(int Left, int Right);"
            )
                .Yield()
        );
}
