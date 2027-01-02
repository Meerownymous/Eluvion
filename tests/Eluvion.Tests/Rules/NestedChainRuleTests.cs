using Eluvion.Snippers.Chains;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class NestedChainRuleTests
{
    [Fact]
    public async Task ReportsElv30ForABranchInAPathOfABranch() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, step.Branch(() => true, step, step), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForABranchingStepInAPathOfABranch() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, new BranchAsCraft<int, int>(() => true, step, step), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForABranchingStepWithAnImpliedClass() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { BranchAsCraft<int, int> Built(ICraft<int, int> step) { return new(() => true, new BranchAsCraft<int, int>(() => true, step, step), step); } }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForASwitchInAPathOfABranch() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, new CraftSwitch<int, int>([], step), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForABranchInTheStepOfAConditional() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ICraft<int, Tonga.IOptional<int>> Built(ICraft<int, int> step) => new ConditionalCraft<int, int>(new Eluvion.Fact.AsFact<int>(value => value > 0), step.Branch(() => true, step, step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForABranchInTheCaseOfASwitch() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Switch([new ConditionalCraft<int, int>(new Eluvion.Fact.AsFact<int>(value => value > 0), step.Branch(() => true, step, step))], step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForABranchInTheLambdaOfACase() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<OneOf.OneOf<int, string>> Built(ISeed<OneOf.OneOf<int, string>> seed, IEffect<int> first, IEffect<string> second) => seed.Effect(new Cases<int, string>(_ => first.Branch(() => true, first, first), _ => second)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForAReactionThatBranchesOnACount() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<System.Collections.Generic.IEnumerable<int>> Built(ISeed<System.Collections.Generic.IEnumerable<int>> seed, IEffect<System.Collections.Generic.IEnumerable<int>> step) => seed.AtLeast(1, step, new AtLeast<int>(2, step, step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForASpreadInTheSeedOfAConditional() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<Tonga.IOptional<System.Collections.Generic.IEnumerable<int>>> Built(ISeed<System.Collections.Generic.IEnumerable<int>> seed) => new ConditionalSeed<System.Collections.Generic.IEnumerable<int>>(() => System.Threading.Tasks.Task.FromResult(true), seed.Spread().Drained()); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForAChainInTheLambdaOfACraft() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Craft(value => value.AsSeed().Craft(step).Yield()); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForAChainInTheLambdaOfAnEffect() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, IEffect<int> step) => seed.Effect(async value => { await new AsSeed<int>(value).Effect(step).Yield(); }); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForAChainInTheLambdaOfATrigger() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ISeed<int> other, IEffect<int> step) => seed.Trigger(async () => { await other.Effect(step).Yield(); }); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForAChainInTheLambdaOfAStepObject() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Craft(new AsCraft<int, int>(value => value.AsSeed().Craft(step).Yield())); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv30ForASectionInTheLambdaOfACraft() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, Tonga.IOptional<int>> refusal) => seed.Craft(value => value.AsSeed().VerifiedAgainst(refusal).Settled().Yield()); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsOnlyTheOutermostBranchOfADeepNesting() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, step.Branch(() => true, step.Branch(() => true, step, step), step), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsTheChainOnceForSeveralCallsInALambda() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Craft(value => value.AsSeed().Craft(step).Craft(step).Craft(step).Yield()); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsEachPathThatBranches() =>
        Assert.Equal<string>(
            ["ELV30_NestedChain", "ELV30_NestedChain"],
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, step.Branch(() => true, step, step), step.Branch(() => true, step, step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForOneBranch() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, step, step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForTwoBranchesInARow() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, step, step).Branch(() => true, step, step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAShortChainOfStepsAsAPath() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step, IEffect<int> effect) => seed.Branch(() => true, step.Craft(step).Effect(effect), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConditionalAsTheCaseOfASwitch() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Switch([new ConditionalCraft<int, int>(new Eluvion.Fact.AsFact<int>(value => value > 0), step)], step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConditionalAsARefusal() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISection<int, int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.VerifiedAgainst(new ConditionalCraft<int, int>(new Eluvion.Fact.AsFact<int>(value => value > 0), step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForABranchAsTheCraftOfAChain() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Craft(new BranchAsCraft<int, int>(() => true, step, step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForASpreadBeforeABranch() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<System.Collections.Generic.IEnumerable<int>> Built(ISeed<System.Collections.Generic.IEnumerable<int>> seed, ICraft<int, int> step) => seed.Spread().Matching(value => value > 0).Branch(() => true, step, step).Drained(); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForTheChainOfAUseCase() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { Eluvion.UseCase.UseCaseEnvelope<int, int> Built(ICraft<int, int> step) => throw new System.Exception(); sealed class Counting(ICraft<int, int> step) : Eluvion.UseCase.UseCaseEnvelope<int, int>(seed => seed.Craft(step).Craft(step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForASeedThatALambdaYields() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(ISeed<int> seed, ISeed<int> other) => seed.Craft(_ => other.Yield()); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForABranchOfAnotherLibrary() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { Used Branch(Used first, Used second) => first; Used Built(Used used) => used.Branch(used.Branch(used, used), used); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAStepClassThatBranches() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { sealed class Signed(ICraft<int, int> step) : CraftEnvelope<int, int>(new BranchAsCraft<int, int>(() => true, step, step)); ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, new Signed(step), step); }
                """
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAStepClassThatHoldsAChain() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { sealed class Counted(ICraft<int, int> step) : CraftEnvelope<int, int>(value => value.AsSeed().Craft(step).Yield()); ISeed<int> Built(ISeed<int> seed, ICraft<int, int> step) => seed.Craft(new Counted(step)); }
                """
            ).Yield()
        );

    [Fact]
    public async Task LeavesAChainInAConditionalToElv4() =>
        Assert.Empty(
            await new Diagnosed(
                new NestedChainRule(),
                """
                using Eluvion; using Eluvion.Craft; using Eluvion.Effect; using Eluvion.Flow; using Eluvion.Seed; using Eluvion.Trigger;
                class Used { ISeed<int> Built(bool flag, ISeed<int> seed, ICraft<int, int> step) => seed.Branch(() => true, flag ? step.Branch(() => true, step, step) : step, step); }
                """
            ).Yield()
        );
}
