namespace Eluvion.Reversible;

/// <summary>Reversible section still being built on the section it was opened on.</summary>
public sealed class OpenedReversibleSection<TOrigin, T, TOutcome>(
    ISection<TOrigin, TOutcome> origin,
    IReversible<TOrigin, T> section
) : IReversibleSection<TOrigin, T, TOutcome>
{
    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect) =>
        new OpenedReversibleSection<TOrigin, T, TOutcome>(
            origin,
            section.Effect(effect)
        );

    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new OpenedReversibleSection<TOrigin, T, TOutcome>(
            origin,
            section.Effect(effect, reversal)
        );

    public IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new OpenedReversibleSection<TOrigin, TNext, TOutcome>(
            origin,
            section.Craft(craft)
        );

    public ISection<T, TOutcome> Settled() => origin.Craft(section.Settled());
}
