namespace Eluvion.Seed;

/// <summary>Section that behaves like the given one.</summary>
public abstract class SectionEnvelope<T, TOutcome>(ISection<T, TOutcome> inner) : ISection<T, TOutcome>
{
    public ISection<T, TOutcome> Effect(IEffect<T> effect) => inner.Effect(effect);

    public ISection<T, TOutcome> Trigger(ITrigger trigger) => inner.Trigger(trigger);

    public ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) => inner.Craft(craft);

    public ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome) => inner.Settled(outcome);

    public TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening) => inner.Opened(opening);
}
