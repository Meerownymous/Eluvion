using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Flow;

public sealed class FlowTests
{
    [Fact]
    public async Task AsFlow_SpawnsEveryValue() =>
        Assert.Equal(
            [1, 2, 3],
            await new DrainedSeed<int>(new OneToThree())
                .Yield()
        );

    [Fact]
    public async Task CraftedFlow_TransformsEveryValue() =>
        Assert.Equal(
            ["1", "2", "3"],
            await new DrainedSeed<string>(
                new OneToThree()
                    .Craft(new AsCraft<int, string>(x => x.ToString()))
            ).Yield()
        );

    [Fact]
    public async Task FlowLink_AppliesEffectToEveryValue()
    {
        var seen = new List<int>();
        await new DrainedSeed<int>(
            new OneToThree()
                .Effect(new AsEffect<int>(seen.Add))
        ).Yield();
        Assert.Equal([1, 2, 3], seen);
    }

    [Fact]
    public async Task FlowLink_PassesValuesOnUnchanged() =>
        Assert.Equal(
            [1, 2, 3],
            await new DrainedSeed<int>(
                new OneToThree()
                    .Effect(new AsEffect<int>(_ => { }))
            ).Yield()
        );

    [Fact]
    public async Task FlowLink_FiresTriggerPerValue()
    {
        var count = 0;
        await new DrainedSeed<int>(
            new OneToThree()
                .Trigger(new AsTrigger(() => count++))
        ).Yield();
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task Effect_ActsOnCraftedValue()
    {
        var seen = new List<string>();
        await new DrainedSeed<string>(
            new OneToThree()
                .Craft(new AsCraft<int, string>(x => $"item-{x}"))
                .Effect(new AsEffect<string>(seen.Add))
        ).Yield();
        Assert.Equal(["item-1", "item-2", "item-3"], seen);
    }

    [Fact]
    public async Task Craft_ThatKeepsTheValue_LetsEveryValueOnInOrder() =>
        Assert.Equal(
            [1, 2, 3],
            await new DrainedSeed<int>(
                new OneToThree()
                    .Craft(new AsCraft<int, int>(value => value))
            ).Yield()
        );

    [Fact]
    public async Task Spread_TurnsASeedOfManyIntoAFlow() =>
        Assert.Equal(
            [1, 2, 3],
            await new DrainedSeed<int>(
                new Spread<int>(new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3 }))
            ).Yield()
        );

    [Fact]
    public async Task Spread_CraftsEveryItem() =>
        Assert.Equal(
            [2, 3, 4],
            await new DrainedSeed<int>(
                new Spread<int>(new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3 }))
                    .Craft(new AsCraft<int, int>(x => x + 1))
            ).Yield()
        );

    [Fact]
    public async Task Spread_HonoursTheTokenTheConsumerEnumeratesWith()
    {
        var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var spawned in
                new Spread<int>(new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3 }))
                    .Yield()
                    .WithCancellation(cts.Token)
            )
            { }
        });
    }

    [Fact]
    public async Task LastSpawned_HoldsTheLastValue()
    {
        var last = await new LastSpawnedSeed<int>(new OneToThree())
            .Yield();
        Assert.Equal((true, 3), (last.Has(), last.Value()));
    }

    [Fact]
    public async Task LastSpawned_IsEmptyOnAnEmptyFlow() =>
        Assert.False(
            (
                await new LastSpawnedSeed<int>(
                    new AsFlow<int>(new AsAsync<int>([]))
                ).Yield()
            ).Has()
        );

    [Fact]
    public async Task FirstSpawned_HoldsTheFirstValue()
    {
        var first = await new FirstSpawnedSeed<int>(new OneToThree())
            .Yield();
        Assert.Equal((true, 1), (first.Has(), first.Value()));
    }

    [Fact]
    public async Task FirstSpawned_IsEmptyOnAnEmptyFlow() =>
        Assert.False(
            (
                await new FirstSpawnedSeed<int>(
                    new AsFlow<int>(new AsAsync<int>([]))
                ).Yield()
            ).Has()
        );

    [Fact]
    public async Task FirstSpawned_StopsAfterTheFirstValue()
    {
        var seen = 0;
        await new FirstSpawnedSeed<int>(
            new OneToThree()
                .Effect(new AsEffect<int>(_ => seen++))
        ).Yield();
        Assert.Equal(1, seen);
    }

    [Fact]
    public async Task Drained_IsEmptyOnAnEmptyFlow() =>
        Assert.Empty(
            await new DrainedSeed<int>(
                new AsFlow<int>(new AsAsync<int>([]))
            ).Yield()
        );
}
