namespace Eluvion;

/// <summary>Reversible section opened on a section, which it turns back into when finished.</summary>
public interface IReversibleSection<TOrigin, T, TOutcome>
{
    /// <summary>This section, followed by the given effect, which has nothing to take back.</summary>
    IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect);

    /// <summary>This section, followed by the given effect and the reversal that takes it back.</summary>
    IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal);

    /// <summary>This section, with its value transformed further by the given craft.</summary>
    IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>The section this one was opened on, continued with this one finished.</summary>
    ISection<T, TOutcome> Settled();
}
