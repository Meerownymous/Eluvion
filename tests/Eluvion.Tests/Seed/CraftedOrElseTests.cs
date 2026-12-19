using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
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
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative")
                )
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, TimeSpan>>(number => number * 2),
                    DateTime.UnixEpoch
                )
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}",
                    _ => "taken"
                )
        );

    [Fact]
    public async Task AnswersOtherwiseWhereTheCraftMakesItsOtherCase() =>
        Assert.Equal(
            "taken",
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative")
                )
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero),
                    DateTime.UnixEpoch
                )
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}",
                    _ => "taken"
                )
        );

    [Fact]
    public async Task AnswersOtherwiseInTheCaseTheAnswerIs() =>
        Assert.Equal(
            "taken in 1970",
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, DateTime, string>>(number => number < 0, _ => "negative")
                )
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero),
                    DateTime.UnixEpoch
                )
                .Yield(
                    number => $"counted {number}",
                    moment => $"taken in {moment.Year}",
                    reason => $"refused: {reason}"
                )
        );

    [Fact]
    public async Task LeavesTheOutcomeToARefusalThatAnswers() =>
        Assert.Equal(
            "refused: negative",
            await new AsSeed<int>(-3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative")
                )
                .CraftOrElse(
                    new AsCraft<int, OneOf<int, TimeSpan>>(_ => TimeSpan.Zero),
                    DateTime.UnixEpoch
                )
                .Yield(
                    number => $"counted {number}",
                    reason => $"refused: {reason}",
                    _ => "taken"
                )
        );

    [Fact]
    public async Task NotesTheCraftItIsGivenAsAStepOfTheRun()
    {
        var passages = new List<Passage>();
        var halved = new Halved();
        await new Watched<OneOf<int, string, DateTime>>(
            new AsSeed<int>(3)
                .VerifiedAgainst(
                    new AsCase<int, OneOf<int, string, DateTime>>(number => number < 0, _ => "negative")
                )
                .CraftOrElse(
                    halved,
                    DateTime.UnixEpoch
                )
                .Settled(),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Contains(passages, passage => passage.Step == halved);
    }
}
