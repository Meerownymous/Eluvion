namespace Eluvion.Seed;

/// <summary>An effect to open on a seed, made with the extending of its chain.</summary>
public sealed class SeedEffectOpening<T>(Func<IExtending, IEffect<T>> extendingAsEffect)
    : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Effect(
            extendingAsEffect(extending)
        );
}
