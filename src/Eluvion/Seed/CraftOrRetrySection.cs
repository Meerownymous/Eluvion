using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A section with its value crafted, in as many attempts as given where the craft throws.</summary>
public sealed class CraftOrRetrySection<T, TCrafted, TOutcome>(
    ISection<T, TOutcome> origin,
    ICraft<T, TCrafted> craft,
    int attempts
) : SectionEnvelope<TCrafted, TOutcome>(
    origin.Opened(
        new SectionCraftOpening<T, TCrafted, TOutcome>(extending =>
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    )
);
