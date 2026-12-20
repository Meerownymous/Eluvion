using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Flow;

public sealed class ObservedTests
{
    [Fact]
    public async Task Yield_EffectReceivesEachValue()
    {
        var subscribers = new List<IObserver<int>>();
        var received = new List<int>();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            ).Effect(
                new AsEffect<int>(received.Add)
            )
        ).Yield();

        subscribers[0].OnNext(1);
        subscribers[0].OnNext(2);
        subscribers[0].OnNext(3);
        subscribers[0].OnCompleted();

        await task;

        Assert.Equal([1, 2, 3], received);
    }

    [Fact]
    public async Task Yield_MultipleEffects_FiredInOrder()
    {
        var subscribers = new List<IObserver<int>>();
        var log = new List<string>();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            ).Effect(
                new AsEffect<int>(_ => log.Add("first"))
            ).Effect(
                new AsEffect<int>(_ => log.Add("second"))
            )
        ).Yield();

        subscribers[0].OnNext(1);
        subscribers[0].OnCompleted();

        await task;

        Assert.Equal(["first", "second"], log);
    }

    [Fact]
    public async Task Yield_TriggerFiredPerValue()
    {
        var subscribers = new List<IObserver<int>>();
        var count = 0;

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            ).Trigger(
                new AsTrigger(() => count++)
            )
        ).Yield();

        subscribers[0].OnNext(0);
        subscribers[0].OnNext(0);
        subscribers[0].OnNext(0);
        subscribers[0].OnCompleted();

        await task;

        Assert.Equal(3, count);
    }

    [Fact]
    public async Task Yield_CraftRunsPerValue()
    {
        var subscribers = new List<IObserver<int>>();

        var task = new Drained<string>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            ).Craft(
                new AsCraft<int, string>(x => $"item-{x}")
            )
        ).Yield();

        subscribers[0].OnNext(1);
        subscribers[0].OnNext(2);
        subscribers[0].OnCompleted();

        Assert.Equal(["item-1", "item-2"], await task);
    }

    [Fact]
    public async Task Yield_StopsWhenObservableCompletes()
    {
        var subscribers = new List<IObserver<int>>();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            )
        ).Yield();

        subscribers[0].OnNext(1);
        subscribers[0].OnCompleted();
        subscribers[0].OnNext(2); // emitted after Complete — must be ignored

        Assert.Equal([1], await task);
    }

    [Fact]
    public async Task Yield_StopsOnCancellation()
    {
        var subscribers = new List<IObserver<int>>();
        var cts = new CancellationTokenSource();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers)
            ),
            cts.Token
        ).Yield();

        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(() => task);
    }

    [Fact]
    public async Task Yield_UnsubscribesOnComplete()
    {
        var subscribers = new List<IObserver<int>>();
        var subscription = new MemoryStream();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers, subscription)
            )
        ).Yield();

        subscribers[0].OnCompleted();
        await task;

        Assert.False(subscription.CanRead); // a released stream reads no more
    }

    [Fact]
    public async Task Yield_UnsubscribesOnCancellation()
    {
        var subscribers = new List<IObserver<int>>();
        var subscription = new MemoryStream();
        var cts = new CancellationTokenSource();

        var task = new Drained<int>(
            new Observed<int>(
                new ListedObservable<int>(subscribers, subscription)
            ),
            cts.Token
        ).Yield();

        await cts.CancelAsync();

        await Record.ExceptionAsync(() => task);

        Assert.False(subscription.CanRead); // a released stream reads no more
    }
}
