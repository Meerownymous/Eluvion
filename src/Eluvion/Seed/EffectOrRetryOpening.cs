using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>Effect to open on a seed, tried up to the given number of times.</summary>
public sealed class EffectOrRetryOpening<T>(IEffect<T> effect, int attempts) : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Effect(
            new Retrying<T>(
                extending.Extended(effect),
                attempts
            )
        );
}

/// <summary>Effect to open on a section, tried up to the given number of times.</summary>
public sealed class EffectOrRetryOpening<T, TOutcome>(IEffect<T> effect, int attempts)
    : IOpening<ISection<T, TOutcome>, ISection<T, TOutcome>>
{
    public ISection<T, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Effect(
            new Retrying<T>(
                extending.Extended(effect),
                attempts
            )
        );
}
