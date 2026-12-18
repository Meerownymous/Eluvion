using Eluvion.Craft;
using Eluvion.Seed;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class AnsweredOutcomeTests
{
    [Fact]
    public async Task AnswersTheOutcomeOfASeedByTheFunctionThatMatchesIt() =>
        Assert.Equal(
            "refused: too small",
            await new AsSeed<OneOf<int, string>>("too small")
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}"
                )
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
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}"
                )
        );

    [Fact]
    public async Task AnswersWhatTheStepsOfASectionMake() =>
        Assert.Equal(
            "counted 6",
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string>>(number => number < 0, _ => "negative")
                )
                .Craft(
                    new AsCraft<int, OneOf<int, string>>(number => number * 2)
                )
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}"
                )
        );

    [Fact]
    public async Task AnswersAnOutcomeOfFourCases() =>
        Assert.Equal(
            "late",
            await new AsSeed<OneOf<int, string, DateTime, TimeSpan>>(
                TimeSpan.FromHours(1)
            )
                .Yield(
                    _ => "number",
                    _ => "text",
                    _ => "moment",
                    _ => "late"
                )
        );
}
