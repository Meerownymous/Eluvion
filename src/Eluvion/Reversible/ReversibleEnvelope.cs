namespace Eluvion.Reversible;

/// <summary>A section delegating to the given section.</summary>
public abstract class ReversibleEnvelope<TOrigin, T>(IReversible<TOrigin, T> origin) : IReversible<TOrigin, T>
{
    public IReversible<TOrigin, T> Effect(IEffect<T> fire) => origin.Effect(fire);

    public IReversible<TOrigin, T> Effect(IEffect<T> fire, IEffect<T> reversal) =>
        origin.Effect(fire, reversal);

    public IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) => origin.Craft(craft);

    public ICraft<TOrigin, T> Settled() => origin.Settled();
}
