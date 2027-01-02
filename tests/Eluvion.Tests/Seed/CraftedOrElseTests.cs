using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Replycate;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class CraftedOrElseTests
{
    [Fact]
    public async Task PassesOnWhatTheCraftMakes() =>
        Assert.Equal(
            "counted 6",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(number => number * 2), (_, _) => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task AnswersOtherwiseWhereTheCraftMakesItsOtherCase() =>
        Assert.Equal(
            "taken",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), (_, _) => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task AnswersOtherwiseInTheCaseTheAnswerIs() =>
        Assert.Equal(
            "taken in 1970",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), (_, _) => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", moment => $"taken in {moment.Year}", reason => $"refused: {reason}")
        );

    [Fact]
    public async Task AnswersFromTheValueBeforeTheCraft() =>
        Assert.Equal(
            "taken 3",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string>>(number => number < 0, _ => DateTime.UnixEpoch))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), (number, _) => $"taken {number}")
                .Yield(number => $"counted {number}", _ => "refused", answer => answer)
        );

    [Fact]
    public async Task PassesOnTheRefusalOfTheCraft() =>
        Assert.Equal<OneOf<int, Conflict>>(
            new Conflict("changed"),
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new ConditionalCraft<int, OneOf<int, Conflict>>(number => number < 0, _ => new Conflict("negative"))
                ).CraftOrElse(
                    new AsCraft<int, OneOf<int, Conflict>>(_ => new Conflict("changed")),
                    (_, conflict) => conflict
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task PassesOnTheRefusalOfTheCraftBesideOtherRefusals() =>
        Assert.Equal<OneOf<int, string, Conflict>>(
            new Conflict("changed"),
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, Conflict>>(number => number < 0, _ => "negative"))
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, Conflict>>(_ => new Conflict("changed")),
                    (_, conflict) => conflict
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task AnswersFromTheValueAndTheRefusal() =>
        Assert.Equal<OneOf<int, Conflict, string>>(
            "3 changed",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, Conflict, string>>(number => number < 0, _ => new Conflict()))
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, Conflict>>(_ => new Conflict("changed")),
                    (number, conflict) => $"{number} {conflict.Content()}"
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task LeavesOutTheAnswerOfARefusalIfTheCraftPasses() =>
        Assert.Equal<OneOf<int, Conflict>>(
            6,
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new ConditionalCraft<int, OneOf<int, Conflict>>(number => number < 0, _ => new Conflict("negative"))
                ).CraftOrElse(new AsCraft<int, OneOf<int, Conflict>>(number => number * 2), (_, conflict) => conflict)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task PassesOnALengthForANameBesideOneRefusal() =>
        Assert.Equal<OneOf<int, Conflict>>(
            3,
            await new AsSeed<string>("Ada")
                .VerifiedAgainst(
                    new ConditionalCraft<string, OneOf<int, Conflict>>(name => name.Length == 0, _ => new Conflict("empty"))
                ).CraftOrElse(
                    new AsCraft<string, OneOf<int, Conflict>>(name => name.Length),
                    (_, conflict) => conflict
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task PassesOnALengthForANameBesideSeveralRefusals() =>
        Assert.Equal<OneOf<int, NoSuch, Unacceptable, Conflict>>(
            3,
            await new AsSeed<string>("Ada")
                .VerifiedAgainst(
                    new ConditionalCraft<string, OneOf<int, NoSuch, Unacceptable, Conflict>>(
                        name => name.Length == 0,
                        _ => new NoSuch("name")
                    )
                ).CraftOrElse(
                    new AsCraft<string, OneOf<int, Conflict>>(name => name.Length),
                    (_, conflict) => conflict
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task PassesOnADateForANameIfTheCraftTakesAnyObject() =>
        Assert.Equal<OneOf<DateTime, NoSuch, Conflict>>(
            DateTime.UnixEpoch,
            await new AsSeed<string>("Ada")
                .VerifiedAgainst(
                    new ConditionalCraft<string, OneOf<DateTime, NoSuch, Conflict>>(name => name.Length == 0, _ => new NoSuch("name"))
                ).CraftOrElse(
                    new AsCraft<object, OneOf<DateTime, Conflict>>(_ => DateTime.UnixEpoch),
                    (_, conflict) => conflict
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task AnswersFromTheNameInsteadOfItsLength() =>
        Assert.Equal<OneOf<int, NoSuch, Conflict>>(
            new Conflict("Ada changed"),
            await new AsSeed<string>("Ada")
                .VerifiedAgainst(
                    new ConditionalCraft<string, OneOf<int, NoSuch, Conflict>>(name => name.Length == 0, _ => new NoSuch("name"))
                ).CraftOrElse(
                    new AsCraft<string, OneOf<int, Conflict>>(_ => new Conflict("changed")),
                    (name, conflict) => new Conflict($"{name} {conflict.Content()}")
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task LeavesTheOutcomeToARefusalThatAnswers() =>
        Assert.Equal(
            "refused: negative",
            await new AsSeed<int>(-3)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero), (_, _) => DateTime.UnixEpoch)
                .Yield(number => $"counted {number}", reason => $"refused: {reason}", _ => "taken")
        );

    [Fact]
    public async Task RecordsTheCraftItIsGivenInARecordedRun()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, OneOf<int, string, DateTime>>(seed =>
            seed.VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new Halved(), (_, _) => DateTime.UnixEpoch)
                .Settled()
        ).Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield(3);
        Assert.Contains(passages, passage => passage.Step == $"{typeof(Halved)}");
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
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfTwoOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfTwoOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfThreeOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string, Guid>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfFourOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfFiveOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfFiveOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfFiveOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfFiveOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFiveOfFiveOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFiveOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseSixOfSixOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFiveOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseSixOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string, decimal>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string, decimal>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseSevenOfSevenOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, string>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseOneOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseTwoOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, string, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseThreeOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, string, Guid, DateOnly, TimeOnly, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFourOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, string, DateOnly, TimeOnly, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseFiveOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, string, TimeOnly, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseSixOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string, decimal, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, string, decimal, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseSevenOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, string, long>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, string, long>>(number => number < 0, _ => "negative"))
                .CraftOrElse(new AfterFailures(1), (SectionBroke failure) => failure.Message)
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task MakesCaseEightOfEightOfTheFailureInASection() =>
        Assert.Equal<OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long, string>>(
            "down",
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, DateTime, TimeSpan, Guid, DateOnly, TimeOnly, decimal, long, string>>(number => number < 0, _ => "negative"))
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
        ).Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield(3);
        Assert.Contains(passages, passage => passage.Step == $"{typeof(AfterFailures)}");
    }
}
