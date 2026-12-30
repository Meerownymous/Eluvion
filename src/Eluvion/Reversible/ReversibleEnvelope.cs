namespace Eluvion.Reversible;

/// <summary>Reversible section that behaves like the given one.</summary>
public abstract class ReversibleEnvelope<TOrigin, T>(IReversible<TOrigin, T> inner) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> effect) => inner.Effect(effect);

    public IReversible<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        inner.Effect(effect, reversal);

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) => inner.Craft(craft);

    public ICraft<TOrigin, T> Settled() => inner.Settled();
}
