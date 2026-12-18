using Eluvion.Craft;
using Eluvion.Fact;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class AsCaseTests
{
    [Fact]
    public async Task AnswersWhereTheFactHolds() =>
        Assert.Equal(
            -3,
            (await new AsCase<int, int>(
                new AsFact<int>(number => number > 0),
                new AsCraft<int, int>(number => -number)
            )
                .Yield(3)
            )
                .Value()
        );

    [Fact]
    public async Task AnswersNothingWhereItDoesNot() =>
        Assert.False(
            (await new AsCase<int, int>(
                new AsFact<int>(number => number > 0),
                new AsCraft<int, int>(number => -number)
            )
                .Yield(-3)
            )
                .Has()
        );

    [Fact]
    public async Task CraftsNothingWhereItDoesNot()
    {
        var crafted = 0;
        await new AsCase<int, int>(_ => false, number => ++crafted)
            .Yield(1);
        Assert.Equal(0, crafted);
    }

    [Fact]
    public async Task AnswersWhereAQuestionThatTakesItsTimeHolds() =>
        Assert.Equal(
            "ada is taken",
            (await new AsCase<string, string>(
                async name =>
                {
                    await Task.Yield();
                    return name == "ada";
                },
                name => $"{name} is taken"
            )
                .Yield("ada")
            )
                .Value()
        );

    [Fact]
    public async Task AnswersNothingWhereAQuestionThatTakesItsTimeDoesNotHold() =>
        Assert.False(
            (await new AsCase<string, string>(
                name => Task.FromResult(name == "ada"),
                _ => "taken"
            )
                .Yield("grace")
            )
                .Has()
        );

    [Fact]
    public async Task AnswersWithTheGivenOutcome() =>
        Assert.Equal(
            "found",
            (await new AsCase<int, string>(
                new AsFact<int>(_ => true),
                "found"
            )
                .Yield(0)
            )
                .Value()
        );
}
