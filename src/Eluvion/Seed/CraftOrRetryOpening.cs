using Eluvion.Craft;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Craft to open on a seed, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted>(ICraft<T, TCrafted> craft, int attempts)
    : OpeningEnvelope<ISeed<T>, ISeed<TCrafted>>((origin, extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    );

/// <summary>Craft to open on a section, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted, TOutcome>(ICraft<T, TCrafted> craft, int attempts)
    : OpeningEnvelope<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>((origin, extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    );
