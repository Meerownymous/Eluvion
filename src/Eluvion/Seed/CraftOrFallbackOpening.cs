using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>Craft to open on a seed, replaced by a fallback if it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISeed<T>, ISeed<TCrafted>>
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

    public ISeed<TCrafted> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            extendingAsCraft(extending)
        );
}

/// <summary>Craft to open on a section, replaced by a fallback if it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted, TOutcome>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>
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

    public ISection<TCrafted, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            extendingAsCraft(extending)
        );
}
