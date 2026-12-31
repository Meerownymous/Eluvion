using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>Seed that runs a cancellable async function on the value it yields.</summary>
public sealed class SeedLink<TSeed>(ISeed<TSeed> inner, Func<TSeed, CancellationToken, Task> valueAsAct) : ISeed<TSeed>
{
    /// <summary>Seed that runs an async function on the value it yields.</summary>
    public SeedLink(ISeed<TSeed> inner, Func<TSeed, Task> valueAsAct) : this(inner, (value, _) => valueAsAct(value))
    { }

    /// <summary>Seed that fires the given trigger after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, ITrigger trigger) : this(inner, (_, cancel) => trigger.Fire(cancel))
    { }

    /// <summary>Seed that applies the given effect to its value after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, IEffect<TSeed> effect) : this(inner, effect.Act)
    { }

    public async Task<TSeed> Yield(CancellationToken cancel = default)
    {
        var result = await inner.Yield(cancel);
        cancel.ThrowIfCancellationRequested();
        await valueAsAct(result, cancel);
        return result;
    }

    public ISeed<TSeed> Trigger(ITrigger trigger) =>
        new SeedLink<TSeed>(this, trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) =>
        new SeedLink<TSeed>(this, effect);

    public ISeed<TNewSeed> Craft<TNewSeed>(ICraft<TSeed, TNewSeed> craft) =>
        new CraftedSeed<TSeed, TNewSeed>(this, craft);

    public TOpened Opened<TOpened>(IOpening<ISeed<TSeed>, TOpened> opening) => opening.Opened(this, new Unextending());
}