namespace Eluvion.Watch;

/// <summary>Flow that passes each further step through the given extending before it joins the chain.</summary>
public sealed class ExtendedFlow<T>(IFlow<T> origin, IExtending extending) : IFlow<T>
{
    public IAsyncEnumerable<T> Yield(CancellationToken cancel = default) => origin.Yield(cancel);

    public IFlow<T> Trigger(ITrigger trigger) =>
        new ExtendedFlow<T>(
            origin.Trigger(
                extending.Extended(trigger)
            ),
            extending
        );

    public IFlow<T> Effect(IEffect<T> effect) =>
        new ExtendedFlow<T>(
            origin.Effect(
                extending.Extended(effect)
            ),
            extending
        );

    public IFlow<TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ExtendedFlow<TNext>(
            origin.Craft(
                extending.Extended(craft)
            ),
            extending
        );

    public TOpened Opened<TOpened>(IOpening<IFlow<T>, TOpened> opening) => opening.Opened(this, extending);
}
