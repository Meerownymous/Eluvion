using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Tests.Flow;
using Eluvion.Trigger;
using Tonga.Scalar;
using Xunit;

namespace Eluvion.Tests;

public sealed class SmartsTests
{
    // ---- entry points ----

    [Fact]
    public async Task AsSeed_OnAValue() =>
        Assert.Equal(
            42,
            await 42.AsSeed().Yield()
        );

    [Fact]
    public async Task AsSeed_OnATask_UnwrapsIt() =>
        Assert.Equal(
            42,
            await Task.FromResult(42)
                .AsSeed()
                .Yield()
        );

    [Fact]
    public async Task AsSeed_OnAFactory_UnwrapsIt() =>
        Assert.Equal(
            42,
            await ((Func<int>)(() => 42)).AsSeed().Yield()
        );

    [Fact]
    public async Task AsSeed_OnAnAsyncFactory_UnwrapsIt() =>
        Assert.Equal(
            42,
            await ((Func<Task<int>>)(() => Task.FromResult(42))).AsSeed().Yield()
        );

    [Fact]
    public async Task AsSeed_OnAScalar_UnwrapsIt() =>
        Assert.Equal(
            42,
            await new AsScalar<int>(42)
                .AsSeed<int>()
                .Yield()
        );

    [Fact]
    public async Task AsCraft_OnAFunction() =>
        Assert.Equal(
            "42",
            await ((Func<int, string>)(x => x.ToString())).AsCraft().Yield(42)
        );

    [Fact]
    public async Task AsEffect_OnAnAction()
    {
        var seen = 0;
        await ((Action<int>)(x => seen = x)).AsEffect().Act(42);
        Assert.Equal(42, seen);
    }

    [Fact]
    public async Task AsTrigger_OnAnAction()
    {
        var called = false;
        await ((Action)(() => called = true)).AsTrigger().Fire();
        Assert.True(called);
    }

    [Fact]
    public async Task AsFlow_OnAnAsyncSequence() =>
        Assert.Equal(
            [1, 2, 3],
            await new AsAsync<int>([1, 2, 3])
                .AsFlow()
                .Drained()
                .Yield()
        );

    [Fact]
    public async Task AsFlow_OnAnObservable()
    {
        var subscribers = new List<IObserver<int>>();
        var task = new ListedObservable<int>(subscribers)
            .AsFlow()
            .Drained()
            .Yield();

        subscribers[0].OnNext(1);
        subscribers[0].OnNext(2);
        subscribers[0].OnCompleted();

        Assert.Equal([1, 2], await task);
    }

    [Fact]
    public async Task Spread_OnASeedOfMany() =>
        Assert.Equal(
            [1, 2, 3],
            await new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3 })
                .Spread()
                .Drained()
                .Yield()
        );

    [Fact]
    public async Task Spread_OnASeedOfAnAsyncSequence() =>
        Assert.Equal(
            [1, 2, 3],
            await new AsSeed<IAsyncEnumerable<int>>(new AsAsync<int>([1, 2, 3]))
                .Spread()
                .Drained()
                .Yield()
        );

    // ---- exits ----

    [Fact]
    public async Task LastSpawned_OnAFlow() =>
        Assert.Equal(
            3,
            (await new AsAsync<int>([1, 2, 3])
                .AsFlow()
                .LastSpawned()
                .Yield()
            ).Value()
        );

    [Fact]
    public async Task FirstSpawned_OnAFlow() =>
        Assert.Equal(
            1,
            (await new AsAsync<int>([1, 2, 3])
                .AsFlow()
                .FirstSpawned()
                .Yield()
            ).Value()
        );

    // ---- the whole chain, without a single new ----

    [Fact]
    public async Task AChainOfSmartsOnly_EndsInItsLastValue() =>
        Assert.Equal(
            "item-3",
            (await new AsAsync<int>([1, 2, 3])
                .AsFlow()
                .Craft(x => $"item-{x}")
                .Effect(_ => { })
                .Trigger(() => { })
                .LastSpawned()
                .Yield()
            ).Value()
        );

    [Fact]
    public async Task AChainOfSmartsOnly_ActsOnEveryValue()
    {
        var seen = new List<string>();
        await new AsAsync<int>([1, 2, 3])
            .AsFlow()
            .Craft(x => $"item-{x}")
            .Effect(seen.Add)
            .Trigger(() => { })
            .LastSpawned()
            .Yield();
        Assert.Equal(["item-1", "item-2", "item-3"], seen);
    }

    [Fact]
    public async Task AChainOfSmartsOnly_FiresForEveryValue()
    {
        var fired = 0;
        await new AsAsync<int>([1, 2, 3])
            .AsFlow()
            .Craft(x => $"item-{x}")
            .Effect(_ => { })
            .Trigger(() => fired++)
            .LastSpawned()
            .Yield();
        Assert.Equal(3, fired);
    }
}
