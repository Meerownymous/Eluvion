using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Watch;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Tests.Flow;
using Eluvion.UseCase;
using Tonga;
using Xunit;

namespace Eluvion.Tests.Watch;

public sealed class ExtendedUseCaseTests
{
    [Fact]
    public async Task Outcome_GivesWhatTheUseCaseGives() =>
        Assert.Equal(
            6,
            await new NumberDoubling()
                .Extended(new Unextending())
                .Yield(3)
        );

    [Fact]
    public async Task Outcome_RecordsWhatACraftOfTheChainTookAndYielded()
    {
        var passages = new List<Passage>();
        await new PieceCounting()
            .Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield(new("Tea", 2));
        Assert.Equal(
            ["Took Wish { Product = Tea, Count = 2 }", "Yielded 2 Tea"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheRefusalOfASection()
    {
        var passages = new List<Passage>();
        await new NumberSigning()
            .Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield(-3);
        Assert.Contains(
            $"{typeof(Negative)}",
            passages.Select(passage => passage.Step)
        );
    }

    [Fact]
    public async Task Outcome_RecordsWhatAStepThrew()
    {
        var passages = new List<Passage>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
                seed.Effect(
                    new Broken<int>(new SectionBroke("broken"))
                )
            ).Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield(3)
        );
        Assert.Equal(
            [$"{typeof(Broken<int>)} Threw"],
            passages.Select(passage => $"{passage.Step} {passage.Deed}")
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
                    seed.Effect(new Broken<int>(cause))
                ).Extended(
                    new RecordedSteps(new ListRecording(new List<Passage>()))
                ).Yield(3)
            )
        );
    }

    [Fact]
    public async Task Outcome_RecordsWhatATriggerFired()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Trigger(new WrittenLine(new List<string>(), "written"))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal(
            [$"{typeof(WrittenLine)} Fired"],
            passages.Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheWritesReversalsAndFailureBucketOfAFailedSection()
    {
        var passages = new List<Passage>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
                seed.Reversible(new InList<ReversalFailure<int>>(new List<ReversalFailure<int>>()))
                    .Effect(new InOrder<int>(new List<string>(), "booked"), new InOrder<int>(new List<string>(), "unbooked"))
                    .Effect(
                        new Broken<int>(new SectionBroke("unsaved")),
                        new Broken<int>(new SectionBroke("unremoved"))
                    ).Settled()
            ).Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield(3)
        );
        Assert.Equal(
            [$"{typeof(InOrder<int>)} Acted", $"{typeof(Broken<int>)} Threw", $"{typeof(Broken<int>)} Threw", $"{typeof(InList<ReversalFailure<int>>)} Acted", $"{typeof(InOrder<int>)} Acted"],
            passages.Where(passage => passage.Step.StartsWith($"{typeof(InOrder<>).Namespace}."))
                .Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheWritesOfAReversibleSectionOnAVerifiedSectionInsideItsSwitch()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.VerifiedAgainst(new Negative())
                .Reversible(new InList<ReversalFailure<int>>(new List<ReversalFailure<int>>()))
                .Effect(new InOrder<int>(new List<string>(), "booked"), new InOrder<int>(new List<string>(), "unbooked"))
                .Settled()
                .Craft(new NumberAsText())
                .Settled()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal(
            [
                $"{typeof(CraftSwitch<int, string>)} Took", $"{typeof(Negative)} Took", $"{typeof(Negative)} Yielded", $"{typeof(InOrder<int>)} Acted", $"{typeof(NumberAsText)} Took",
                $"{typeof(NumberAsText)} Yielded", $"{typeof(CraftSwitch<int, string>)} Yielded"
            ],
            passages.Where(passage =>
                new[] { $"{typeof(CraftSwitch<int, string>)}", $"{typeof(Negative)}", $"{typeof(InOrder<int>)}", $"{typeof(NumberAsText)}" }
                    .Contains(passage.Step)
            ).Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheEffectABranchPicked()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Branch(() => false, new InOrder<int>(new List<string>(), "picked"), new InList<int>(new List<int>()))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal(
            [$"{typeof(InList<int>)} Acted", $"{typeof(BranchAsEffect<int>)} Acted"],
            passages.Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheEffectACountPicked()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
            seed.AtLeast(2, new InOrder<IEnumerable<int>>(new List<string>(), "met"), new InList<IEnumerable<int>>(new List<IEnumerable<int>>()))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1]);
        Assert.Equal(
            [$"{typeof(InList<IEnumerable<int>>)} Acted", $"{typeof(AtLeast<int>)} Acted"],
            passages.Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheCaseThatAnsweredASwitchInsideIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.Switch<int, string>([new Negative()], new NumberAsText())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(-3);
        Assert.Equal(
            [$"{typeof(CraftSwitch<int, string>)} Took", $"{typeof(Negative)} Took", $"{typeof(Negative)} Yielded", $"{typeof(CraftSwitch<int, string>)} Yielded"],
            passages.Select(passage => $"{passage.Step} {passage.Deed}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheValuesAFlowSpawnedAndActedOn()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
            seed.Spread()
                .Effect(new InList<int>(new List<int>()))
                .Drained()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1, 2]);
        Assert.Equal(
            ["Spawned 1", "Acted 1", "Spawned 2", "Acted 2"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheValuesAnAsyncSequenceSpawnedAndActedOn()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IAsyncEnumerable<int>, IEnumerable<int>>(seed =>
            seed.Spread()
                .Effect(new InList<int>(new List<int>()))
                .Drained()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(new AsAsyncEnumerable<int>([1, 2]));
        Assert.Equal(
            ["Spawned 1", "Acted 1", "Spawned 2", "Acted 2"],
            passages.Select(passage => $"{passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task Outcome_RecordsTheStepsAfterADrainedFlow()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, int>(seed =>
            seed.Spread()
                .Drained()
                .Craft(new CountOf<int>())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1, 2]);
        Assert.Equal($"{typeof(CountOf<int>)} Yielded 2", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepsAfterTheFirstValueOfAFlow()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IOptional<int>>(seed =>
            seed.Spread()
                .FirstSpawned()
                .Effect(new InList<IOptional<int>>(new List<IOptional<int>>()))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1, 2]);
        Assert.Equal($"{typeof(InList<IOptional<int>>)} Acted", $"{passages[^1].Step} {passages[^1].Deed}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepsAfterTheLastValueOfAFlow()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IOptional<int>>(seed =>
            seed.Spread()
                .LastSpawned()
                .Trigger(new WrittenLine(new List<string>(), "written"))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1, 2]);
        Assert.Equal($"{typeof(WrittenLine)} Fired", $"{passages[^1].Step} {passages[^1].Deed}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterFunctionsOnASeed()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.Craft(number => number * 2)
                .Effect(_ => { })
                .Trigger(() => { })
                .Craft(new NumberAsText())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 6", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterACraftThatIsRetriedOrFallsBack()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            seed.CraftOrRetry(new Doubled(), 2)
                .CraftOrFallback(new Doubled(), () => 0)
                .Craft(new NumberAsText())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 12", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterFunctionsOnAFlow()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<string>>(seed =>
            seed.Spread()
                .Craft(number => number * 2)
                .Effect(_ => { })
                .Trigger(() => { })
                .Craft(new NumberAsText())
                .Drained()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([3]);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 6", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterASelection()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<string>>(seed =>
            seed.Spread()
                .Matching(number => number > 3)
                .Craft(new NumberAsText())
                .Drained()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([3, 4]);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 4", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterAnEnvelopeAroundASeed()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, string>(seed =>
            new DoubledSeed(seed)
                .Craft(new NumberAsText())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 6", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }

    [Fact]
    public async Task Outcome_RecordsTheStepAfterAnEnvelopeAroundAFlow()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, IEnumerable<string>>(seed =>
            new DoubledFlow(seed.Spread())
                .Craft(new NumberAsText())
                .Drained()
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([3]);
        Assert.Equal($"{typeof(NumberAsText)} Yielded 6", $"{passages[^1].Step} {passages[^1].Deed} {passages[^1].Value}");
    }
}
