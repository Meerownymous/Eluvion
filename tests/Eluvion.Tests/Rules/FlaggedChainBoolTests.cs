using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedChainBoolTests
{
    [Fact]
    public async Task ReportsElv1ForASeedOfBool() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { void Takes(Eluvion.ISeed<bool> given) { } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv1ForAStepYieldingABoolThroughItsEnvelope() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Checked : Eluvion.Craft.CraftEnvelope<string, bool> "
                    + "{ public Checked() : base(given => given.Length > 0) { } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv1ForAStepBuiltInPlaceOnABool() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { object Built() => new Eluvion.Effect.AsEffect<bool>(given => { }); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAChainOfObjects() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { void Takes(Eluvion.ICraft<string, int> given) { } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForABoolInAStepsOwnMethod() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Longest : Eluvion.Craft.CraftEnvelope<string, string> "
                    + "{ public Longest() : base(given => given) { } "
                    + "bool Longer(string given) => given.Length > 0; }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConditionHandedToABranchingStep() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { Eluvion.ICraft<string, string> Built("
                    + "System.Func<bool> condition, Eluvion.ICraft<string, string> onTrue, "
                    + "Eluvion.ICraft<string, string> onFalse"
                    + ") => new Eluvion.Craft.CraftBranch<string, string>(condition, onTrue, onFalse); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv1ForAUseCaseOfBool() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { void Takes(Eluvion.IUseCase<int, bool> given) { } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv1ForASectionOfBool() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { void Takes(Eluvion.ISection<int, bool> given) { } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv1ForAReversibleSectionOfBool() =>
        Assert.Equal<string>(
            ["ELV1"],
            await new Diagnosed(
                new FlaggedChainBool(),
                "class Used { void Takes(Eluvion.IReversibleSection<int, bool, string> given) { } }"
            ).Yield()
        );
}
