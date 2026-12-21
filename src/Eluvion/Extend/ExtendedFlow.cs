namespace Eluvion.Extend;

/// <summary>A flow whose further steps are each handed through the given extending before they join the chain.</summary>
public sealed class ExtendedFlow<T>(IFlow<T> origin, IExtending extending) : IFlow<T>
{
    public IAsyncEnumerable<T> Yield(CancellationToken ct = default) => origin.Yield(ct);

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
