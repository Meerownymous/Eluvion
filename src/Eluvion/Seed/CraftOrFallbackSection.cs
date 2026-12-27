using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A section with its value crafted, or with a fallback in its place where the craft throws.</summary>
public sealed class CraftOrFallbackSection<T, TCrafted, TOutcome> : SectionEnvelope<TCrafted, TOutcome>
{
    /// <summary>A section that falls back on what the function gives.</summary>
    public CraftOrFallbackSection(ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback) : base(
        origin.Opened(
            new SectionCraftOpening<T, TCrafted, TOutcome>(extending =>
                new BackFalling<T, TCrafted>(
                    extending.Extended(craft),
                    fallback
                )
            )
        )
    )
    { }

    /// <summary>A section that falls back on another craft of the same value.</summary>
    public CraftOrFallbackSection(ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback) : base(
        origin.Opened(
            new SectionCraftOpening<T, TCrafted, TOutcome>(extending =>
                new BackFalling<T, TCrafted>(
                    extending.Extended(craft),
                    extending.Extended(fallback)
                )
            )
        )
    )
    { }
}
