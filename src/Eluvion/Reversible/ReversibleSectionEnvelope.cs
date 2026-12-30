namespace Eluvion.Reversible;

/// <summary>Reversible section on a section that behaves like the given one.</summary>
public abstract class ReversibleSectionEnvelope<TOrigin, T, TOutcome>(IReversibleSection<TOrigin, T, TOutcome> inner)
    : IReversibleSection<TOrigin, T, TOutcome>
{
    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect) => inner.Effect(effect);

    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        inner.Effect(effect, reversal);

    public IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) => inner.Craft(craft);

    public ISection<T, TOutcome> Settled() => inner.Settled();
}
