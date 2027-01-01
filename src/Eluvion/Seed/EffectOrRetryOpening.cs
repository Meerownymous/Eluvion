using Eluvion.Effect;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Effect to open on a seed, tried up to the given number of times.</summary>
public sealed class EffectOrRetryOpening<T>(IEffect<T> effect, int attempts) : OpeningEnvelope<ISeed<T>, ISeed<T>>((origin, extending) =>
    origin.Effect(
        new Retrying<T>(
            extending.Extended(effect),
            attempts
        )
    )
);

/// <summary>Effect to open on a section, tried up to the given number of times.</summary>
public sealed class EffectOrRetryOpening<T, TOutcome>(IEffect<T> effect, int attempts)
    : OpeningEnvelope<ISection<T, TOutcome>, ISection<T, TOutcome>>((origin, extending) =>
        origin.Effect(
            new Retrying<T>(
                extending.Extended(effect),
                attempts
            )
        )
    );

public static partial class SeedSmarts
{
    /// <summary>This seed, with the effect applied to its value, tried up to the given number of times if the effect throws.</summary>
    public static ISeed<T> EffectOrRetry<T>(
        this ISeed<T> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(new EffectOrRetryOpening<T>(effect, attempts));

    /// <summary>This section, with the effect applied to its value, tried up to the given number of times if the effect throws.</summary>
    public static ISection<T, TOutcome> EffectOrRetry<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(new EffectOrRetryOpening<T, TOutcome>(effect, attempts));
}
