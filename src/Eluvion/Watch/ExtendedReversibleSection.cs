namespace Eluvion.Watch;

/// <summary>
/// A reversible section opened on a section, whose further steps and reversals are each handed through the given extending.
/// </summary>
public sealed class ExtendedReversibleSection<TOrigin, T, TOutcome>(
    IReversibleSection<TOrigin, T, TOutcome> origin,
    IExtending extending
) : IReversibleSection<TOrigin, T, TOutcome>
{
    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect) =>
        new ExtendedReversibleSection<TOrigin, T, TOutcome>(
            origin.Effect(
                extending.Extended(effect)
            ),
            extending
        );

    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new ExtendedReversibleSection<TOrigin, T, TOutcome>(
            origin.Effect(
                extending.Extended(effect),
                extending.Extended(reversal)
            ),
            extending
        );

    public IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new ExtendedReversibleSection<TOrigin, TNext, TOutcome>(
            origin.Craft(
                extending.Extended(craft)
            ),
            extending
        );

    public ISection<T, TOutcome> Settled() =>
        // the section was opened on an extended section, so the section it settles into is extended already
        origin.Settled();
}
