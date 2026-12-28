namespace Eluvion.Seed;

/// <summary>A seed delegating to another one.</summary>
public abstract class SeedEnvelope<TSeed>(ISeed<TSeed> inner) : ISeed<TSeed>
{
    /// <summary>A seed delegating to the seed the function picks at every yield.</summary>
    public SeedEnvelope(Func<ISeed<TSeed>> inner) : this(
        new AsSeed<TSeed>(() =>
            inner()
                .Yield()
        )
    )
    { }

    /// <summary>A seed delegating to the given async function.</summary>
    public SeedEnvelope(Func<Task<TSeed>> seed) : this(new AsSeed<TSeed>(seed))
    { }

    /// <summary>A seed delegating to the given section, finished here, its value being the outcome already.</summary>
    public SeedEnvelope(ISection<TSeed, TSeed> section) : this(section.Settled())
    { }

    public Task<TSeed> Yield() => inner.Yield();

    public ISeed<TSeed> Trigger(ITrigger trigger) => inner.Trigger(trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) => inner.Effect(effect);

    public ISeed<TOut> Craft<TOut>(ICraft<TSeed, TOut> craft) => inner.Craft(craft);

    public TOpened Opened<TOpened>(IOpening<ISeed<TSeed>, TOpened> opening) => inner.Opened(opening);
}
