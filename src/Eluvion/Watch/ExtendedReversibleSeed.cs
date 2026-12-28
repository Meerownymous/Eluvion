namespace Eluvion.Watch;

/// <summary>
/// A reversible section opened on a seed, whose further steps and reversals are each handed through the given extending.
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
        // the section was opened on an extended seed, so the seed it settles into is extended already
        origin.Settled();
}
