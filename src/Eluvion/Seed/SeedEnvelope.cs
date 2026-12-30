namespace Eluvion.Seed;

/// <summary>Seed that behaves like the given one.</summary>
public abstract class SeedEnvelope<TSeed>(ISeed<TSeed> inner) : ISeed<TSeed>
{
    /// <summary>Seed that behaves like the one the function picks at every yield.</summary>
    public SeedEnvelope(Func<ISeed<TSeed>> inner) : this(
        new AsSeed<TSeed>(() =>
            inner()
                .Yield()
        )
    )
    { }

    /// <summary>Seed made of an async function.</summary>
    public SeedEnvelope(Func<Task<TSeed>> seed) : this(new AsSeed<TSeed>(seed))
    { }

    /// <summary>Seed that finishes the given section, whose value is already the outcome.</summary>
    public SeedEnvelope(ISection<TSeed, TSeed> section) : this(section.Settled())
    { }

    public Task<TSeed> Yield() => inner.Yield();

    public ISeed<TSeed> Trigger(ITrigger trigger) => inner.Trigger(trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) => inner.Effect(effect);

    public ISeed<TOut> Craft<TOut>(ICraft<TSeed, TOut> craft) => inner.Craft(craft);

    public TOpened Opened<TOpened>(IOpening<ISeed<TSeed>, TOpened> opening) => inner.Opened(opening);
}
