namespace Eluvion.Reversible;

/// <summary>A reversible section under construction on the section it was opened on.</summary>
public sealed class OpenedReversibleSection<TOrigin, T, TOutcome>(
    ISection<TOrigin, TOutcome> origin,
    IReversible<TOrigin, T> section
) : IReversibleSection<TOrigin, T, TOutcome>
{
    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect) =>
        new OpenedReversibleSection<TOrigin, T, TOutcome>(
            origin,
            section.Effect(effect)
        );

    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new OpenedReversibleSection<TOrigin, T, TOutcome>(
            origin,
            section.Effect(effect, reversal)
        );

    public IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new OpenedReversibleSection<TOrigin, TNext, TOutcome>(
            origin,
            section.Craft(craft)
        );

    public ISection<T, TOutcome> Settled() => origin.Craft(section.Settled());
}

public static partial class ReversibleSmarts
{
    /// <summary>A reversible section opened on this section, its failed reversals going to the given failure bucket.</summary>
    public static IReversibleSection<T, T, TOutcome> Reversible<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<ReversalFailure<T>> failureBucket
    ) =>
        new OpenedReversibleSection<T, T, TOutcome>(
            origin,
            new AsReversible<T>(failureBucket)
        );
}
