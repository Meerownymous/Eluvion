using Eluvion.Seed;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Flow over the given async sequence.</summary>
public sealed class AsFlow<T>(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : IFlow<T>
{
    /// <summary>Flow that spawns the values of the given async sequence.</summary>
    public AsFlow(IAsyncEnumerable<T> source) : this(
        new Spread<T>(
            new AsSeed<IAsyncEnumerable<T>>(source)
        ).Yield
    )
    { }

    /// <summary>Flow that spawns everything the given observable emits.</summary>
    public AsFlow(IObservable<T> source) : this(new Observed<T>(source).Yield)
    { }

    public IAsyncEnumerable<T> Yield(CancellationToken cancel = default) => tokenAsValues(cancel);

    public IFlow<T> Trigger(ITrigger trigger) => new FlowLink<T>(this, trigger);

    public IFlow<T> Effect(IEffect<T> effect) => new FlowLink<T>(this, effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) =>
        new CraftedFlow<T, TNewSpawn>(this, craft);

    public TOpened Opened<TOpened>(IOpening<IFlow<T>, TOpened> opening) => opening.Opened(this, new Unextending());
}

public static partial class FlowSmarts
{
    /// <summary>Flow that spawns the values of this async sequence.</summary>
    public static IFlow<T> AsFlow<T>(this IAsyncEnumerable<T> source) => new AsFlow<T>(source);

    /// <summary>Flow that spawns everything this observable emits.</summary>
    public static IFlow<T> AsFlow<T>(this IObservable<T> source) => new AsFlow<T>(source);
}
