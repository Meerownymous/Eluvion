namespace Eluvion.Flow;

/// <summary>A flow delegating to another one.</summary>
public abstract class FlowEnvelope<T>(IFlow<T> inner) : IFlow<T>
{
    /// <summary>A flow spawning what a function hands out.</summary>
    public FlowEnvelope(Func<CancellationToken, IAsyncEnumerable<T>> tokenAsValues) : this(new AsFlow<T>(tokenAsValues))
    { }

    public IAsyncEnumerable<T> Yield(CancellationToken ct = default) => inner.Yield(ct);

    public IFlow<T> Trigger(ITrigger trigger) => inner.Trigger(trigger);

    public IFlow<T> Effect(IEffect<T> effect) => inner.Effect(effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) => inner.Craft(craft);

    public TOpened Opened<TOpened>(IOpening<IFlow<T>, TOpened> opening) => inner.Opened(opening);
}
