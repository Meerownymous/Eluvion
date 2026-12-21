using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using Tonga.Optional;
using Xunit;

namespace Eluvion.Tests.Watch;

public sealed class WatchedUseCaseTests
{
    [Fact]
    public async Task Outcome_GivesWhatTheUseCaseGives() =>
        Assert.Equal(
            6,
            await new NumberDoubling()
                .Watched(new NoRecording())
                .Yield(3)
        );

    [Fact]
    public async Task Outcome_RecordsWhatACraftOfTheChainTookAndYielded()
    {
        var passages = new List<Passage>();
        await new PieceCounting()
            .Watched(
                new ListRecording(passages)
            ).Yield(new("Tea", 2));
        Assert.Equal(
            ["Took Wish { Product = Tea, Count = 2 }", "Yielded 2 Tea", "Yielded 2 Tea"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheUseCaseItselfLast()
    {
        var passages = new List<Passage>();
        await new NumberDoubling()
            .Watched(
                new ListRecording(passages)
            ).Yield(3);
        Assert.Equal(
            typeof(NumberDoubling),
            passages.Last()
                .Step
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheRefusalOfASection()
    {
        var passages = new List<Passage>();
        await new NumberSigning()
            .Watched(
                new ListRecording(passages)
            ).Yield(-3);
        Assert.Contains(
            "Eluvion.Tests.Examples.Negative",
            passages.Select(passage => $"{passage.Step}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsWhatAStepAndTheUseCaseThrew()
    {
        var passages = new List<Passage>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
                seed.Effect(
                    new Broken<int>(
                        new SectionBroke("broken")
                    )
                )
            ).Watched(
                new ListRecording(passages)
            ).Yield(3)
        );
        Assert.Equal(
            ["Broken`1 Threw", "AsUseCase`2 Threw"],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_LetsWhatAStepThrewCarryOnOutwardsUnchanged()
    {
        var cause = new SectionBroke("broken");
        Assert.Same(
            cause,
            await Record.ExceptionAsync(() =>
                new AsUseCase<int, int>(seed =>
                    seed.Effect(
                        new Broken<int>(cause)
                    )
                ).Watched(
                    new ListRecording(new List<Passage>())
                ).Yield(3)
            )
        );
    }

    [Fact]
    public async Task Outcome_RecordsWhatATriggerFired()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Trigger(
                new WrittenLine(new List<string>(), "written")
            )
        ).Watched(
            new ListRecording(passages)
        ).Yield(3);
        Assert.Equal(
            "WrittenLine Fired",
            $"{passages[0].Step.Name} {passages[0].Deed}"
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheWritesReversalsAndFailureBucketOfAFailedSection()
    {
        var passages = new List<Passage>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
                seed.Reversible(
                    new InList<ReversalFailure<int>>(new List<ReversalFailure<int>>())
                ).Effect(
                    new InOrder<int>(new List<string>(), "booked"),
                    new InOrder<int>(new List<string>(), "unbooked")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("unsaved")
                    ),
                    new Broken<int>(
                        new SectionBroke("unremoved")
                    )
                ).Settled()
            ).Watched(
                new ListRecording(passages)
            ).Yield(3)
        );
        Assert.Equal(
            [
                "Settled`2 Took", "InOrder`1 Acted", "Broken`1 Threw", "Broken`1 Threw", "InList`1 Acted",
                "InOrder`1 Acted", "Settled`2 Threw", "AsUseCase`2 Threw"
            ],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheWritesOfAReversibleSectionOnAVerifiedSection()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.VerifiedAgainst(new Negative())
                .Reversible(
                    new InList<ReversalFailure<int>>(new List<ReversalFailure<int>>())
                ).Effect(
                    new InOrder<int>(new List<string>(), "booked"),
                    new InOrder<int>(new List<string>(), "unbooked")
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(number => $"{number}")
                ).Settled()
        ).Watched(
            new ListRecording(passages)
        ).Yield(3);
        Assert.Equal(
            [
                "CraftSwitch`2 Took", "Negative Took", "Negative Yielded", "Settled`2 Took", "InOrder`1 Acted",
                "Settled`2 Yielded", "AsCraft`2 Took", "AsCraft`2 Yielded", "AsCraft`2 Took", "AsCraft`2 Yielded",
                "CraftSwitch`2 Yielded", "AsUseCase`2 Yielded"
            ],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheEffectABranchPicked()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Branch(
                () => false,
                new InOrder<int>(new List<string>(), "picked"),
                new InList<int>(new List<int>())
            )
        ).Watched(
            new ListRecording(passages)
        ).Yield(3);
        Assert.Equal(
            ["InList`1 Acted", "EffectBranch`1 Acted", "AsUseCase`2 Yielded"],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheEffectACountPicked()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
            seed.AtLeast(
                2,
                new InOrder<IEnumerable<int>>(new List<string>(), "met"),
                new InList<IEnumerable<int>>(new List<IEnumerable<int>>())
            )
        ).Watched(
            new ListRecording(passages)
        ).Yield([1]);
        Assert.Equal(
            ["InList`1 Acted", "AtLeast`1 Acted", "AsUseCase`2 Yielded"],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheCaseThatAnsweredASwitch()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.Switch<int, string>(
                [new Negative()],
                new AsCraft<int, string>(_ => "positive")
            )
        ).Watched(
            new ListRecording(passages)
        ).Yield(-3);
        Assert.Equal(
            ["CraftSwitch`2 Took", "Negative Took", "Negative Yielded", "CraftSwitch`2 Yielded", "AsUseCase`2 Yielded"],
            passages.Select(passage => $"{passage.Step.Name} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheValuesAFlowSpawnedAndActedOn()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
            seed.Spread()
                .Effect(
                    new InList<int>(new List<int>())
                ).Drained()
        ).Watched(
            new ListRecording(passages)
        ).Yield([1, 2]);
        Assert.Equal(
            ["Spawned 1", "Acted 1", "Spawned 2", "Acted 2"],
            passages.SkipLast(1)
                .Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }
}
