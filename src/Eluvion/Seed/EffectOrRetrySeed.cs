using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>A seed with an effect applied to its value, in as many attempts as given where the effect throws.</summary>
public sealed class EffectOrRetrySeed<T>(
    ISeed<T> origin,
    IEffect<T> effect,
    int attempts
) : SeedEnvelope<T>(
    origin.Opened(
        new SeedEffectOpening<T>(extending =>
            new Retrying<T>(
                extending.Extended(effect),
                attempts
            )
        )
    )
);
