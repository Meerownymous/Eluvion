using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A seed with its value crafted, or with a fallback in its place where the craft throws.</summary>
public sealed class CraftOrFallbackSeed<T, TCrafted> : SeedEnvelope<TCrafted>
{
    /// <summary>A seed that falls back on what the function gives.</summary>
    public CraftOrFallbackSeed(ISeed<T> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback) : base(
        origin.Opened(
            new SeedCraftOpening<T, TCrafted>(extending =>
                new BackFalling<T, TCrafted>(
                    extending.Extended(craft),
                    fallback
                )
            )
        )
    )
    { }

    /// <summary>A seed that falls back on another craft of the same value.</summary>
    public CraftOrFallbackSeed(ISeed<T> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback) : base(
        origin.Opened(
            new SeedCraftOpening<T, TCrafted>(extending =>
                new BackFalling<T, TCrafted>(
                    extending.Extended(craft),
                    extending.Extended(fallback)
                )
            )
        )
    )
    { }
}
