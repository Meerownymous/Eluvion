namespace Eluvion;

public interface IReversibleSeed<TOrigin, T>
{
    /// <summary>This section with the given effect appended, which has nothing to take back.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> fire);

    /// <summary>This section with the given effect appended, taken back by the given reversal.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> fire, IEffect<T> reversal);

    /// <summary>This section with its value further transformed by the given craft.</summary>
    IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section finished, as the seed it was opened on carried through the section.</summary>
    ISeed<T> Settled();
}
