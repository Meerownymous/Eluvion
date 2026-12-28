namespace Eluvion.Watch;

/// <summary>A section whose further steps are each handed through the given extending before they join the chain.</summary>
public sealed class ExtendedSection<T, TOutcome>(ISection<T, TOutcome> origin, IExtending extending) : ISection<T, TOutcome>
{
    public ISection<T, TOutcome> Effect(IEffect<T> effect) =>
        new ExtendedSection<T, TOutcome>(
            origin.Effect(
                extending.Extended(effect)
            ),
            extending
        );

    public ISection<T, TOutcome> Trigger(ITrigger trigger) =>
        new ExtendedSection<T, TOutcome>(
            origin.Trigger(
                extending.Extended(trigger)
            ),
            extending
        );

    public ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ExtendedSection<TNext, TOutcome>(
            origin.Craft(
                extending.Extended(craft)
            ),
            extending
        );

    public ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome) =>
        // the section was opened on an extended seed, so the seed it settles into is extended already
        origin.Settled(
            extending.Extended(outcome)
        );

    public TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening) => opening.Opened(this, extending);
}
