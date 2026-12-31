namespace Eluvion.Flow;

/// <summary>Flow that behaves like the given one.</summary>
public abstract class FlowEnvelope<T>(IFlow<T> inner) : IFlow<T>
{
    /// <summary>Flow that spawns the values a function returns.</summary>
    public FlowEnvelope(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : this(new AsFlow<T>(tokenAsValues))
    { }

    public IAsyncEnumerable<T> Yield(CancellationToken cancel = default) => inner.Yield(cancel);

    public IFlow<T> Trigger(ITrigger trigger) => inner.Trigger(trigger);

    public IFlow<T> Effect(IEffect<T> effect) => inner.Effect(effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) => inner.Craft(craft);

    public TOpened Opened<TOpened>(IOpening<IFlow<T>, TOpened> opening) => inner.Opened(opening);
}
