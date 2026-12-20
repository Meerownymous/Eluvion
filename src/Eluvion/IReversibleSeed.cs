namespace Eluvion;

/// <summary>A reversible section opened on a seed, finished into a seed.</summary>
public interface IReversibleSeed<TOrigin, T>
{
    /// <summary>This section with the given effect appended, which has nothing to take back.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect);

    /// <summary>This section with the given effect appended, taken back by its reversal.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section with its value further transformed by the given craft.</summary>
    IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section finished, as the seed it was opened on carried through the section.</summary>
    ISeed<T> Settled();
}
