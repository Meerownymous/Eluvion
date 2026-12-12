using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedChainInABranchTests
{
    [Fact]
    public async Task ReportsElv4ForAChainBuiltInAnIf() =>
        Assert.Equal<string>(
            ["ELV4"],
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "bool flag, Eluvion.ISeed<string> seed, Eluvion.ICraft<string, string> craft"
                    + ") { if (flag) return seed.Craft(craft); return seed; } }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv4ForAChainBuiltInAConditional() =>
        Assert.Equal<string>(
            ["ELV4"],
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "bool flag, Eluvion.ISeed<string> seed, Eluvion.ICraft<string, string> craft"
                    + ") => flag ? seed.Craft(craft) : seed; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv4ForAChainBuiltInASwitchStatement() =>
        Assert.Equal<string>(
            ["ELV4"],
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "int kind, Eluvion.ISeed<string> seed, Eluvion.ICraft<string, string> craft"
                    + ") { switch (kind) { case 1: return seed.Craft(craft); default: return seed; } } }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv4ForAChainBuiltInASwitchExpression() =>
        Assert.Equal<string>(
            ["ELV4"],
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "int kind, Eluvion.ISeed<string> seed, Eluvion.ICraft<string, string> craft"
                    + ") => kind switch { 1 => seed.Craft(craft), _ => seed }; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForABranchThatOnlyPicksAStep() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "bool flag, Eluvion.ISeed<string> seed, "
                    + "Eluvion.ICraft<string, string> first, Eluvion.ICraft<string, string> second"
                    + ") => seed.Craft(flag ? first : second); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAnIfInAStepsOwnMethod() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Counted : Eluvion.Craft.CraftEnvelope<string, int> "
                    + "{ public Counted() : base(given => given.Length) { } "
                    + "int Longer(string given) { if (given.Length > 0) return given.Length; return 0; } }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForABranchingStepTakingTheConditionAndBothSteps() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ICraft<string, string> Built("
                    + "System.Func<bool> condition, Eluvion.ICraft<string, string> onTrue, "
                    + "Eluvion.ICraft<string, string> onFalse"
                    + ") => new Eluvion.Craft.CraftBranch<string, string>(condition, onTrue, onFalse); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForABranchingStepPickingWhichStepYields() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { System.Threading.Tasks.Task<string> Yielded("
                    + "System.Func<bool> condition, Eluvion.ICraft<string, string> onTrue, "
                    + "Eluvion.ICraft<string, string> onFalse, string ipt"
                    + ") => (condition() ? onTrue : onFalse).Yield(ipt); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAChainBuiltOutsideABranch() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedChainInABranch(),
                "class Used { Eluvion.ISeed<string> Built("
                    + "Eluvion.ISeed<string> seed, Eluvion.ICraft<string, string> craft"
                    + ") => seed.Craft(craft); }"
            )
                .Yield()
        );
}
