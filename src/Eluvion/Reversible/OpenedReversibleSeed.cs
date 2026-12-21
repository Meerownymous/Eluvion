namespace Eluvion.Reversible;

/// <summary>A section under construction on the seed it was opened on.</summary>
public sealed class OpenedReversibleSeed<TOrigin, T>(ISeed<TOrigin> origin, IReversible<TOrigin, T> section)
    : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect) =>
        new OpenedReversibleSeed<TOrigin, T>(
            origin,
            section.Effect(effect)
        );

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new OpenedReversibleSeed<TOrigin, T>(
            origin,
            section.Effect(effect, reversal)
        );

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new OpenedReversibleSeed<TOrigin, TNext>(
            origin,
            section.Craft(craft)
        );

    public ISeed<T> Settled() => origin.Craft(section.Settled());
}

public static partial class ReversibleSmarts
{
    /// <summary>A section opened on this seed, its failed reversals going to the given failure bucket.</summary>
    public static IReversibleSeed<T, T> Reversible<T>(
        this ISeed<T> origin, IEffect<ReversalFailure<T>> failureBucket
    ) =>
        new OpenedReversibleSeed<T, T>(
            origin,
            new AsReversible<T>(failureBucket)
        );
}
