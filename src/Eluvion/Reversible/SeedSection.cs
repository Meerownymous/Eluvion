namespace Eluvion.Reversible;

/// <summary>A section under construction on the seed it was opened on.</summary>
public sealed class SeedSection<TOrigin, T>(ISeed<TOrigin> origin, IReversible<TOrigin, T> section)
    : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> fire) =>
        new SeedSection<TOrigin, T>(
            origin,
            section.Effect(fire)
        );

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> fire, IEffect<T> reversal) =>
        new SeedSection<TOrigin, T>(
            origin,
            section.Effect(fire, reversal)
        );

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new SeedSection<TOrigin, TNext>(
            origin,
            section.Craft(craft)
        );

    public ISeed<T> Settled() => origin.Craft(section.Settled());
}

public static partial class ReversibleSmarts
{
    /// <summary>A section opened on this seed, which its failed reversals are reported to.</summary>
    public static IReversibleSeed<T, T> Reversible<T>(
        this ISeed<T> origin, IEffect<ReversalFailure<T>> failureEffect
    ) =>
        new SeedSection<T, T>(
            origin,
            new AsReversible<T>(failureEffect)
        );
}
