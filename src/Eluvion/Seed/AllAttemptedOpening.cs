using Eluvion.Effect;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Effect to open on a seed of many values, attempted on every value even if some fail.</summary>
public sealed class AllAttemptedOpening<T>(IEffect<T> effect)
    : OpeningEnvelope<ISeed<IEnumerable<T>>, ISeed<IEnumerable<T>>>((origin, extending) =>
        origin.Effect(
            new AllAttempted<T>(
                extending.Extended(effect)
            )
        )
    );

/// <summary>Effect to open on a section with many values, attempted on every value even if some fail.</summary>
public sealed class AllAttemptedOpening<T, TOutcome>(IEffect<T> effect)
    : OpeningEnvelope<ISection<IEnumerable<T>, TOutcome>, ISection<IEnumerable<T>, TOutcome>>((origin, extending) =>
        origin.Effect(
            new AllAttempted<T>(
                extending.Extended(effect)
            )
        )
    );
