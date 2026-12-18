using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>
/// A flow spawning what the given function hands out. Every flow in the library is this
/// envelope, so Trigger, Effect and Craft are written here once instead of per flow.
/// </summary>
public abstract class FlowEnvelope<T>(Func<CancellationToken, IAsyncEnumerable<T>> spawn) : IFlow<T>
{
    /// <summary>A flow delegating to the given flow.</summary>
    public FlowEnvelope(IFlow<T> origin) : this(origin.Yield)
    { }

    public IAsyncEnumerable<T> Yield(CancellationToken ct = default) =>
        Watching.Spawned(
            this,
            spawn(ct)
        );

    public IFlow<T> Trigger(ITrigger trigger) => new FlowLink<T>(this, trigger);

    public IFlow<T> Effect(IEffect<T> effect) => new FlowLink<T>(this, effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) =>
        new CraftedFlow<T, TNewSpawn>(this, craft);
}
