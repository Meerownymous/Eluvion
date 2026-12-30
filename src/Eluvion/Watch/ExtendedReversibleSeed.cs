namespace Eluvion.Watch;

/// <summary>
/// Reversible section opened on a seed, which passes each further step and reversal through the given extending.
/// </summary>
public sealed class ExtendedReversibleSeed<TOrigin, T>(IReversibleSeed<TOrigin, T> origin, IExtending extending)
    : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect) =>
        new ExtendedReversibleSeed<TOrigin, T>(
            origin.Effect(
                extending.Extended(effect)
            ),
            extending
        );

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new ExtendedReversibleSeed<TOrigin, T>(
            origin.Effect(
                extending.Extended(effect),
                extending.Extended(reversal)
            ),
            extending
        );

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ExtendedReversibleSeed<TOrigin, TNext>(
            origin.Craft(
                extending.Extended(craft)
            ),
            extending
        );

    public ISeed<T> Settled() =>
        origin.Settled();
}
