namespace Eluvion;

/// <summary>A section of a chain that takes back what it did where one of its steps fails.</summary>
public interface IReversible<TOrigin, T>
{
    /// <summary>This section with the given effect appended, which has nothing to take back.</summary>
    IReversible<TOrigin, T> Effect(IEffect<T> effect);

    /// <summary>This section with the given effect appended, taken back by its reversal.</summary>
    IReversible<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section with its value further transformed by the given craft.</summary>
    IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section finished, as a craft from the value it is entered with, for a part of the library that takes a craft.</summary>
    ICraft<TOrigin, T> Settled();
}
