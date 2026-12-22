namespace Eluvion;

/// <summary>A reversible section opened on a section, finished into that section.</summary>
public interface IReversibleSection<TOrigin, T, TOutcome>
{
    /// <summary>This section with the given effect appended, which has nothing to take back.</summary>
    IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect);

    /// <summary>This section with the given effect appended, taken back by its reversal.</summary>
    IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section with its value further transformed by the given craft.</summary>
    IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section finished, as the section it was opened on carried through it.</summary>
    ISection<T, TOutcome> Settled();
}
