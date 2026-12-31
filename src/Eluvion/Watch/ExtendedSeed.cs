namespace Eluvion.Watch;

/// <summary>Seed that passes each further step through the given extending before it joins the chain.</summary>
public sealed class ExtendedSeed<T>(ISeed<T> origin, IExtending extending) : ISeed<T>
{
    public Task<T> Yield(CancellationToken cancel = default) => origin.Yield(cancel);

    public ISeed<T> Trigger(ITrigger trigger) =>
        new ExtendedSeed<T>(
            origin.Trigger(
                extending.Extended(trigger)
            ),
            extending
        );

    public ISeed<T> Effect(IEffect<T> effect) =>
        new ExtendedSeed<T>(
            origin.Effect(
                extending.Extended(effect)
            ),
            extending
        );

    public ISeed<TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ExtendedSeed<TNext>(
            origin.Craft(
                extending.Extended(craft)
            ),
            extending
        );

    public TOpened Opened<TOpened>(IOpening<ISeed<T>, TOpened> opening) => opening.Opened(this, extending);
}
