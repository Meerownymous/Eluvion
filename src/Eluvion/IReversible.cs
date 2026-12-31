namespace Eluvion;

/// <summary>Section of a chain that takes back what it did if one of its steps fails or the run is cancelled.</summary>
public interface IReversible<TOrigin, T>
{
    /// <summary>This section, followed by the given effect, which has nothing to take back.</summary>
    IReversible<TOrigin, T> Effect(IEffect<T> effect);

    /// <summary>This section, followed by the given effect and the reversal that takes it back.</summary>
    IReversible<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section, with its value transformed further by the given craft.</summary>
    IReversible<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This finished section, as a craft that takes the value the section starts with.</summary>
    ICraft<TOrigin, T> Settled();
}
