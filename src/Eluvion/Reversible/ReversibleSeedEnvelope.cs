namespace Eluvion.Reversible;

/// <summary>Reversible section on a seed that behaves like the given one.</summary>
public abstract class ReversibleSeedEnvelope<TOrigin, T>(IReversibleSeed<TOrigin, T> inner) : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect) => inner.Effect(effect);

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        inner.Effect(effect, reversal);

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) => inner.Craft(craft);

    public ISeed<T> Settled() => inner.Settled();
}
