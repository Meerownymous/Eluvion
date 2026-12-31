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
