using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A craft to open on a seed, giving way to a fallback where it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    /// <summary>A craft to open on a seed, giving way to the fallback where it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                extending.Extended(fallback)
            )
        )
    { }

    /// <summary>A craft to open on a seed, giving way to what the function gives where it throws.</summary>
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

/// <summary>A craft to open on a section, giving way to a fallback where it throws.</summary>
public sealed class CraftOrFallbackOpening<T, TCrafted, TOutcome>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>
{
    /// <summary>A craft to open on a section, giving way to the fallback where it throws.</summary>
    public CraftOrFallbackOpening(ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback)
        : this(extending =>
            new BackFalling<T, TCrafted>(
                extending.Extended(craft),
                extending.Extended(fallback)
            )
        )
    { }

    /// <summary>A craft to open on a section, giving way to what the function gives where it throws.</summary>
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
