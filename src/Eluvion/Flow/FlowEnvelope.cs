using Eluvion.Extend;

namespace Eluvion.Flow;

/// <summary>A flow spawning what a function hands out.</summary>
public abstract class FlowEnvelope<T>(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : IFlow<T>
{
    /// <summary>A flow delegating to the given flow.</summary>
    public FlowEnvelope(IFlow<T> inner) : this(inner.Yield)
    { }

    public IAsyncEnumerable<T> Yield(CancellationToken ct = default) => tokenAsValues(ct);

    public IFlow<T> Trigger(ITrigger trigger) => new FlowLink<T>(this, trigger);

    public IFlow<T> Effect(IEffect<T> effect) => new FlowLink<T>(this, effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) =>
        new CraftedFlow<T, TNewSpawn>(this, craft);

    public TOpened Opened<TOpened>(IOpening<IFlow<T>, TOpened> opening) => opening.Opened(this, new NoExtending());
}
