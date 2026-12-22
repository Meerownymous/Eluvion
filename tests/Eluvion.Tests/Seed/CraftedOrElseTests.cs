using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class CraftedOrElseTests
{
    [Fact]
    public async Task PassesOnWhatTheCraftMakes() =>
        Assert.Equal(
            "counted 6",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(number => number * 2), _ => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task AnswersOtherwiseWhereTheCraftMakesItsOtherCase() =>
        Assert.Equal(
            "taken",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), _ => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task AnswersOtherwiseInTheCaseTheAnswerIs() =>
        Assert.Equal(
            "taken in 1970",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), _ => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", moment => $"taken in {moment.Year}", reason => $"refused: {reason}")
        );

    [Fact]
    public async Task AnswersFromTheValueBeforeTheCraft() =>
        Assert.Equal(
            "taken 3",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, string>>(number => number < 0, _ => DateTime.UnixEpoch))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), number => $"taken {number}")
                .Yield(number => $"counted {number}", _ => "refused", answer => answer)
        );

    [Fact]
    public async Task LeavesTheOutcomeToARefusalThatAnswers() =>
        Assert.Equal(
            "refused: negative",
            await new AsSeed<int>(-3)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), _ => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task RecordsTheCraftItIsGivenInARecordedRun()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, OneOf<int, string, DateTime>>(seed =>
            seed.VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new Halved(), _ => DateTime.UnixEpoch)
                .Settled()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Contains(passages, passage => passage.Step == typeof(Halved));
    }

    [Fact]
    public async Task MakesACaseOfTheFailureOfACraft() =>
        Assert.Equal<OneOf<int, string>>(
            "down",
            await new AsSeed<int>(7)
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Yield()
        );

    [Fact]
    public async Task LeavesTheOutcomeToACraftThatPasses() =>
        Assert.Equal<OneOf<int, string>>(
            7,
            await new AsSeed<int>(7)
                .CraftOrElse(new AfterFailures(0), (SectionBroke failure) => failure.Message)
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfOneOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfTwoOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfTwoOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime, TimeSpan>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, string, TimeSpan>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, TimeSpan, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, string, DateTime, TimeSpan, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, string, TimeSpan, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, TimeSpan, string, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new AsCase<int, OneOf<int, DateTime, TimeSpan, Guid, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task RecordsTheCraftThatFailsInARecordedRun()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, OneOf<int, string>>(seed =>
            seed.CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Contains(passages, passage => passage.Step == typeof(AfterFailures));
    }
}
