using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>A section with an effect applied to its value, in as many attempts as given where the effect throws.</summary>
public sealed class EffectOrRetrySection<T, TOutcome>(
    ISection<T, TOutcome> origin,
    IEffect<T> effect,
    int attempts
) : SectionEnvelope<T, TOutcome>(
    origin.Opened(
        new SectionEffectOpening<T, TOutcome>(extending =>
            new Retrying<T>(
                extending.Extended(effect),
                attempts
            )
        )
    )
);
