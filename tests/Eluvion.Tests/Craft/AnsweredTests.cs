using Eluvion.Craft;
using Eluvion.Seed;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class AnsweredTests
{
    [Fact]
    public async Task AnswersAnOutcomeByTheFunctionThatMatchesIt() =>
        Assert.Equal(
            "refused: too small",
            await new Answered<int, string, string>(
                number => $"counted {number}",
                reason => $"refused: {reason}"
            )
                .Yield("too small")
        );

    [Fact]
    public async Task AnswersTheOutcomeOfASeed() =>
        Assert.Equal(
            "counted 3",
            await new AsSeed<OneOf<int, string>>(3)
                .Answered(
                    number => $"counted {number}",
                    reason => $"refused: {reason}"
                )
                .Yield()
        );

    [Fact]
    public async Task AnswersTheRefusalOfASection() =>
        Assert.Equal(
            "refused: negative",
            await new AsSeed<int>(-3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string>>(number => number < 0, _ => "negative")
                )
                .Craft(
                    new AsCraft<int, OneOf<int, string>>(number => number * 2)
                )
                .Answered(
                    number => $"counted {number}",
                    reason => $"refused: {reason}"
                )
                .Yield()
        );

    [Fact]
    public async Task AnswersAnOutcomeOfNineCases() =>
        Assert.Equal(
            "ninth",
            await new Answered<int, string, DateTime, TimeSpan, Guid, double, decimal, char, byte, string>(
                _ => "first",
                _ => "second",
                _ => "third",
                _ => "fourth",
                _ => "fifth",
                _ => "sixth",
                _ => "seventh",
                _ => "eighth",
                _ => "ninth"
            )
                .Yield((byte)9)
        );
}
