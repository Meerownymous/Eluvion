using Eluvion.Seed;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class AsCaseTests
{
    [Fact]
    public async Task AnswersWhereTheConditionHolds() =>
        Assert.Equal(
            "given",
            (await new AsCase<string>(() => true, "given")
                .Yield()
            )
                .Value()
        );

    [Fact]
    public async Task AnswersNothingWhereItDoesNot() =>
        Assert.False(
            (await new AsCase<string>(() => false, "given")
                .Yield()
            )
                .Has()
        );

    [Fact]
    public async Task AsksAQuestionThatTakesItsTime() =>
        Assert.Equal(
            "asked",
            (await new AsCase<string>(() => Task.FromResult(true), "asked")
                .Yield()
            )
                .Value()
        );

    [Fact]
    public async Task YieldsNoOutcomeWhereTheConditionHoldsNot()
    {
        var yielded = 0;
        await new AsCase<string>(
            () => Task.FromResult(false),
            new AsSeed<string>(() => { yielded++; return "given"; })
        )
            .Yield();
        Assert.Equal(0, yielded);
    }
}
