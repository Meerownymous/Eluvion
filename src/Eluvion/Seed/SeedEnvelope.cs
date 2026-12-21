using Eluvion.Extend;

namespace Eluvion.Seed;

/// <summary>A seed delegating to another one, which the given function gives.</summary>
public abstract class SeedEnvelope<TSeed>(Func<ISeed<TSeed>> inner) : ISeed<TSeed>
{
    /// <summary>A seed delegating to the given async function.</summary>
    public SeedEnvelope(Func<Task<TSeed>> seed) : this(
        new AsSeed<TSeed>(seed)
    )
    { }

    /// <summary>A seed delegating to the given seed.</summary>
    public SeedEnvelope(ISeed<TSeed> inner) : this(() => inner)
    { }

    /// <summary>A seed delegating to the given section, finished here, its value being the outcome already.</summary>
    public SeedEnvelope(ISection<TSeed, TSeed> section) : this(section.Settled())
    { }

    public Task<TSeed> Yield() =>
        inner()
            .Yield();

    public ISeed<TSeed> Trigger(ITrigger trigger) =>
        new SeedLink<TSeed>(this, trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) =>
        new SeedLink<TSeed>(this, effect);

    public ISeed<TOut> Craft<TOut>(ICraft<TSeed, TOut> craft) =>
        new CraftedSeed<TSeed, TOut>(this, craft);

    public TOpened Opened<TOpened>(IOpening<ISeed<TSeed>, TOpened> opening) => opening.Opened(this, new Unextending());
}