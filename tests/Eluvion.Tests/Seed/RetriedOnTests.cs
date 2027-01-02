using Eluvion.Craft;
using Eluvion.Fact;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Replycate;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class RetriedOnTests
{
    [Fact]
    public async Task RunsOnceIfTheOutcomeIsNotRefused()
    {
        var noted = new List<int>();
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
            seed
                .Craft(new CountAfterConflicts(noted, 0))
                .RetriedOn(new Any<Conflict>(), attempts: 3)
        ).Yield(7);
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task GivesTheFirstOutcomeThatIsNotRefused()
    {
        var noted = new List<int>();
        Assert.Equal(
            3,
            (
                await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                    seed
                        .Craft(new CountAfterConflicts(noted, 2))
                        .RetriedOn(new Any<Conflict>(), attempts: 5)
                ).Yield(7)
            ).Value
        );
    }

    [Fact]
    public async Task RunsAsOftenAsItsAttempts()
    {
        var noted = new List<int>();
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
            seed
                .Craft(new CountAfterConflicts(noted, 9))
                .RetriedOn(new Any<Conflict>(), attempts: 3)
        ).Yield(7);
        Assert.Equal([7, 7, 7], noted);
    }

    [Fact]
    public async Task GivesTheRefusalOfTheLastAttempt()
    {
        var noted = new List<int>();
        Assert.Equal(
            new Conflict("3"),
            (
                await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                    seed
                        .Craft(new CountAfterConflicts(noted, 9))
                        .RetriedOn(new Any<Conflict>(), attempts: 3)
                ).Yield(7)
            ).Value
        );
    }

    [Fact]
    public async Task RunsAgainBesideRefusalsIfALengthFollowsAName()
    {
        var conflicts = new Queue<OneOf<int, Conflict>>([new Conflict("changed"), 3]);
        Assert.Equal<OneOf<int, NoSuch, Conflict>>(
            3,
            await new AsUseCase<string, OneOf<int, NoSuch, Conflict>>(seed =>
                seed
                    .VerifiedAgainst(
                        new ConditionalCraft<string, OneOf<int, NoSuch, Conflict>>(name => name.Length == 0, _ => new NoSuch("name"))
                    ).CraftOrElse(
                        new AsCraft<string, OneOf<int, Conflict>>(_ => conflicts.Dequeue()),
                        (_, conflict) => conflict
                    ).RetriedOn(new Any<Conflict>(), attempts: 2)
            ).Yield("Ada")
        );
    }

    [Fact]
    public async Task RunsOnceForARefusalItDoesNotWaitFor()
    {
        var noted = new List<int>();
        await new AsUseCase<int, OneOf<NoSuch, Conflict>>(seed =>
            seed
                .Effect(new InList<int>(noted))
                .Craft(new AsCraft<int, OneOf<NoSuch, Conflict>>(_ => new NoSuch("gone")))
                .RetriedOn(new Any<Conflict>(), attempts: 3)
        ).Yield(7);
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task NamesTheRefusalThatTheOutcomeCannotBe() =>
        Assert.Equal(
            "RetriedOn waits for Conflict, but the outcome is only Int32 or NoSuch.",
            (
                await Assert.ThrowsAsync<ArgumentException>(() =>
                    new AsUseCase<int, OneOf<int, NoSuch>>(seed =>
                        seed
                            .Craft(new AsCraft<int, OneOf<int, NoSuch>>(number => number))
                            .RetriedOn(new Any<Conflict>(), attempts: 2)
                    ).Yield(7)
                )
            ).Message
        );

    [Fact]
    public async Task RunsNoStepIfTheOutcomeCannotBeTheRefusal()
    {
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, OneOf<int, NoSuch>>(seed =>
                seed
                    .Effect(new InList<int>(noted))
                    .Craft(new AsCraft<int, OneOf<int, NoSuch>>(number => number))
                    .RetriedOn(new Any<Conflict>(), attempts: 2)
            ).Yield(7)
        );
        Assert.Empty(noted);
    }

    [Fact]
    public async Task GivesEachAttemptWhatTheUseCaseCreatesForIt()
    {
        var built = 0;
        var noted = new List<int>();
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
        {
            var attempt = ++built;
            return seed
                .Craft(_ => attempt)
                .Craft(new CountAfterConflicts(noted, 9))
                .RetriedOn(new Any<Conflict>(), attempts: 3);
        }).Yield(7);
        Assert.Equal([1, 2, 3], noted);
    }

    [Fact]
    public async Task RunsASectionAgain()
    {
        var noted = new List<int>();
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
            seed
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, Conflict>>(number => number < 0, _ => new Conflict("negative")))
                .Craft(new CountAfterConflicts(noted, 1))
                .RetriedOn(new Any<Conflict>(), attempts: 2)
        ).Yield(7);
        Assert.Equal([7, 7], noted);
    }

    [Fact]
    public async Task ReadsTheWishOnlyOnce()
    {
        var read = 0;
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
            seed
                .Craft(new CountAfterConflicts(new List<int>(), 9))
                .RetriedOn(new Any<Conflict>(), attempts: 3)
        ).Outcome(new AsSeed<int>(() => read++));
        Assert.Equal(1, read);
    }

    [Fact]
    public async Task RunsOnceIfAStepThrows()
    {
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                seed
                    .Craft(new CountAfterConflicts(noted, 9))
                    .Effect(new Broken<OneOf<int, Conflict>>(new SectionBroke("down")))
                    .RetriedOn(new Any<Conflict>(), attempts: 3)
            ).Yield(7)
        );
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task ThrowsWhatAStepThrows()
    {
        var broken = new Broken<OneOf<int, Conflict>>(new SectionBroke("down"));
        await Assert.ThrowsAsync<SectionBroke>(() =>
            new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                seed
                    .Craft(new CountAfterConflicts(new List<int>(), 9))
                    .Effect(broken)
                    .RetriedOn(new Any<Conflict>(), attempts: 3)
            ).Yield(7)
        );
    }

    [Fact]
    public async Task RunsNoFurtherAttemptAfterACancellation()
    {
        using var source = new CancellationTokenSource();
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                seed
                    .Craft(new CountAfterConflicts(noted, 9))
                    .Trigger(source.Cancel)
                    .RetriedOn(new Any<Conflict>(), attempts: 3)
            ).Yield(7, source.Token)
        );
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task ThrowsACancellationInsteadOfAnotherAttempt()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                seed
                    .Craft(new CountAfterConflicts(new List<int>(), 9))
                    .Trigger(source.Cancel)
                    .RetriedOn(new Any<Conflict>(), attempts: 3)
            ).Yield(7, source.Token)
        );
    }

    [Fact]
    public async Task ReportsTheFailureOfAnAttemptInACancelledRun()
    {
        using var source = new CancellationTokenSource();
        Assert.IsType<SectionBroke>(
            (
                await Assert.ThrowsAsync<OperationCanceledException>(() =>
                    new AsUseCase<int, OneOf<int, Conflict>>(seed =>
                        seed
                            .Effect(new BrokenAfter<int>(new CancelledRun<int>(source)))
                            .Craft(new CountAfterConflicts(new List<int>(), 9))
                            .RetriedOn(new Any<Conflict>(), attempts: 3)
                    ).Yield(7, source.Token)
                )
            ).InnerException
        );
    }

    [Fact]
    public async Task RecordsTheStepsOfEachAttempt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, OneOf<int, Conflict>>(seed =>
            seed
                .Craft(new CountAfterConflicts(new List<int>(), 9))
                .RetriedOn(new Any<Conflict>(), attempts: 2)
        ).Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield(3);
        Assert.Equal(
            [(nameof(CountAfterConflicts), Deed.Took), (nameof(CountAfterConflicts), Deed.Yielded), (nameof(CountAfterConflicts), Deed.Took), (nameof(CountAfterConflicts), Deed.Yielded)],
            passages.Select(passage =>
                (
                    passage.Step
                        .Split('.')
                        .Last(),
                    passage.Deed
                )
            )
        );
    }

    [Fact]
    public void CompilesAsTheLastCallOfAUseCase() =>
        Assert.Empty(new ChainErrors("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2)"));

    [Theory]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).Craft(new Kept())")]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).Craft(_ => 1)")]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).Effect(_ => { })")]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).Trigger(() => { })")]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).RetriedOn(new Any<Conflict>(), 2)")]
    [InlineData("seed.Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).AsSeed()")]
    [InlineData("seed.Craft(new Found()).Branch(() => true, new Kept().RetriedOn(new Any<Conflict>(), 2), new Kept())")]
    [InlineData("seed.Craft((value, cancel) => value.AsSeed().Craft(new Found()).RetriedOn(new Any<Conflict>(), 2).Yield(cancel))")]
    public void DoesNotCompileAnywhereElse(string chain) =>
        Assert.NotEmpty(new ChainErrors(chain));
}
