namespace Eluvion.Reversible;

/// <summary>Reversible section still being built on the seed it was opened on.</summary>
public sealed class OpenedReversibleSeed<TOrigin, T>(ISeed<TOrigin> origin, IReversible<TOrigin, T> section)
    : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect) =>
        new OpenedReversibleSeed<TOrigin, T>(
            origin,
            section.Effect(effect)
        );

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new OpenedReversibleSeed<TOrigin, T>(
            origin,
            section.Effect(effect, reversal)
        );

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new OpenedReversibleSeed<TOrigin, TNext>(
            origin,
            section.Craft(craft)
        );

    public ISeed<T> Settled() => origin.Craft(section.Settled());
}
