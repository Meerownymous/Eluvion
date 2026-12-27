using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A seed with its value crafted, in as many attempts as given where the craft throws.</summary>
public sealed class CraftOrRetrySeed<T, TCrafted>(
    ISeed<T> origin,
    ICraft<T, TCrafted> craft,
    int attempts
) : SeedEnvelope<TCrafted>(
    origin.Opened(
        new SeedCraftOpening<T, TCrafted>(extending =>
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    )
);
