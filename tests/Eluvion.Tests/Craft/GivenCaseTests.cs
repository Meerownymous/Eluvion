using Eluvion.Craft;
using Eluvion.Fact;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class GivenCaseTests
{
    [Fact]
    public async Task AnswersWhereTheFactHolds() =>
        Assert.Equal(
            -3,
            (await new GivenCase<int, int>(new AsFact<int>(number => number > 0), new AsCraft<int, int>(number => -number))
                .Yield(3)
            ).Value()
        );

    [Fact]
    public async Task AnswersNothingWhereItDoesNot() =>
        Assert.False(
            (await new GivenCase<int, int>(new AsFact<int>(number => number > 0), new AsCraft<int, int>(number => -number))
                .Yield(-3)
            ).Has()
        );

    [Fact]
    public async Task CraftsNothingWhereItDoesNot()
    {
        var crafted = 0;
        await new GivenCase<int, int>(_ => false, number => ++crafted)
            .Yield(1);
        Assert.Equal(0, crafted);
    }

    [Fact]
    public async Task AnswersWhereAQuestionThatTakesItsTimeHolds() =>
        Assert.Equal(
            "ada is taken",
            (await new GivenCase<string, string>(
                async name =>
                {
                    await Task.Yield();
                    return name == "ada";
                },
                name => $"{name} is taken"
            ).Yield("ada")
            ).Value()
        );

    [Fact]
    public async Task AnswersNothingWhereAQuestionThatTakesItsTimeDoesNotHold() =>
        Assert.False(
            (await new GivenCase<string, string>(name => Task.FromResult(name == "ada"), _ => "taken")
                .Yield("grace")
            ).Has()
        );

    [Fact]
    public async Task AnswersWithTheGivenOutcome() =>
        Assert.Equal(
            "found",
            (await new GivenCase<int, string>(new AsFact<int>(_ => true), "found")
                .Yield(0)
            ).Value()
        );
}
