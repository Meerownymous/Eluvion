using Eluvion.Craft;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Craft to open on a seed, replaced by a fallback if it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : OpeningEnvelope<ISeed<T>, ISeed<TCrafted>>((origin, extending) =>
        origin.Craft(extendingAsCraft(extending))
    )
{
    /// <summary>Craft to open on a seed, replaced by the fallback craft if it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                extending.Extended(fallback)
            )
        )
    { }

    /// <summary>Craft to open on a seed, replaced by the result of the function if it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, Func<TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                fallback
            )
        )
    { }
}

/// <summary>Craft to open on a section, replaced by a fallback if it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted, TOutcome>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : OpeningEnvelope<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>((origin, extending) =>
        origin.Craft(extendingAsCraft(extending))
    )
{
    /// <summary>Craft to open on a section, replaced by the fallback craft if it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                extending.Extended(fallback)
            )
        )
    { }

    /// <summary>Craft to open on a section, replaced by the result of the function if it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, Func<TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                fallback
            )
        )
    { }
}

public static partial class SeedSmarts
{
    /// <summary>This seed, with its value crafted, or with the result of the function if the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrFallback<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted>(craft, fallback));

    /// <summary>This seed, with its value crafted, or crafted by the fallback if the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrFallback<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted>(craft, fallback));

    /// <summary>This section, with its value crafted, or with the result of the function if the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrFallback<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted, TOutcome>(craft, fallback));

    /// <summary>This section, with its value crafted, or crafted by the fallback if the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrFallback<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted, TOutcome>(craft, fallback));
}
