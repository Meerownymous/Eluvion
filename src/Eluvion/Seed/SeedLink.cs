using Eluvion.Extend;

namespace Eluvion.Seed;

/// <summary>A seed that acts on the value it yields.</summary>
public sealed class SeedLink<TSeed>(ISeed<TSeed> inner, Func<TSeed, Task> valueAsAct) : ISeed<TSeed>
{
    /// <summary>A seed that fires the given trigger after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, ITrigger trigger) : this(
        inner, async _ => await trigger.Fire()
    )
    { }

    /// <summary>A seed that applies the given effect to its value after yielding.</summary>
    public SeedLink(ISeed<TSeed> inner, IEffect<TSeed> effect) : this(
        inner, async seed => await effect.Act(seed)
    )
    { }

    public async Task<TSeed> Yield()
    {
        var result = await inner.Yield();
        await valueAsAct(result);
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