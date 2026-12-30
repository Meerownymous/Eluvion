namespace Eluvion;

/// <summary>Reversible section opened on a seed, which it turns back into when finished.</summary>
public interface IReversibleSeed<TOrigin, T>
{
    /// <summary>This section, followed by the given effect, which has nothing to take back.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect);

    /// <summary>This section, followed by the given effect and the reversal that takes it back.</summary>
    IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section, with its value transformed further by the given craft.</summary>
    IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>The seed this section was opened on, continued with this section finished.</summary>
    ISeed<T> Settled();
}
