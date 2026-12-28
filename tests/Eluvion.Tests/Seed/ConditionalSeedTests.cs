using Eluvion.Seed;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class ConditionalSeedTests
{
    [Fact]
    public async Task AnswersWhereTheConditionHolds() =>
        Assert.Equal(
            "given",
            (await new ConditionalSeed<string>(() => true, "given")
                .Yield()
            ).Value()
        );

    [Fact]
    public async Task AnswersNothingWhereItDoesNot() =>
        Assert.False(
            (await new ConditionalSeed<string>(() => false, "given")
                .Yield()
            ).Has()
        );

    [Fact]
    public async Task AsksAQuestionThatTakesItsTime() =>
        Assert.Equal(
            "asked",
            (await new ConditionalSeed<string>(() => Task.FromResult(true), "asked")
                .Yield()
            ).Value()
        );

    [Fact]
    public async Task YieldsNoOutcomeWhereTheConditionHoldsNot()
    {
        var yielded = 0;
        await new ConditionalSeed<string>(() => Task.FromResult(false), new AsSeed<string>(() => { yielded++; return "given"; }))
            .Yield();
        Assert.Equal(0, yielded);
    }
}
