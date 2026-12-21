using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedSmartRunTests
{
    [Fact]
    public async Task ReportsElv14ForASmartThatYieldsWhatItIsCalledOn() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static Task<int> Run(this ISeed<int> seed) => seed.Yield(); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14OnceForASmartThatAwaitsAYield() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static async Task<int> Doubled(this ISeed<int> seed) => await seed.Yield() * 2; }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14ForASmartThatReadsAScalarWhileTheChainIsBuilt() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using Eluvion; using Eluvion.Seed; using Tonga; public static class Smarts { public static ISeed<int> Seeded(this IScalar<int> scalar) => new AsSeed<int>(scalar.Value()); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14ForASmartThatAwaitsSomethingElse() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static async Task<ISeed<int>> Later(this ISeed<int> seed) { await Task.Delay(1); return seed; } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14ForASmartThatLetsAnEffectAct() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static IEffect<int> Acted(this IEffect<int> effect) { effect.Act(1); return effect; } }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForASmartThatWraps() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using Eluvion; using Eluvion.Craft; public static class Smarts { public static ISeed<int> Doubled(this ISeed<int> seed) => seed.Craft(new AsCraft<int, int>(number => number * 2)); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForARunASmartLeavesToTheChain() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using Eluvion; using Eluvion.Seed; public static class Smarts { public static ISeed<int> Later(this ISeed<int> seed) => new AsSeed<int>(async () => await seed.Yield()); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForARunOutsideASmart() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public sealed class Edge { public async Task<int> Run(ISeed<int> seed) => await seed.Yield(); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsNothingForAnExtensionOutsideTheChain() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; public static class Texts { public static async Task<string> Read(this Task<string> text) => await text; }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14ForASmartThatYieldsAUseCase() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static Task<int> Run(this IUseCase<string, int> useCase, ISeed<string> wish) => useCase.Outcome(wish); }"
            ).Yield()
        );

    [Fact]
    public async Task ReportsElv14ForASmartOnAReversibleSectionThatAwaits() =>
        Assert.Equal<string>(
            ["ELV14"],
            await new Diagnosed(
                new FlaggedSmartRun(),
                "using System.Threading.Tasks; using Eluvion; public static class Smarts { public static async Task<IReversibleSection<int, int, string>> Later(this IReversibleSection<int, int, string> section) { await Task.Delay(1); return section; } }"
            ).Yield()
        );
}
