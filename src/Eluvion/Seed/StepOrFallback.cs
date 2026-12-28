namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed with its value crafted, or with what the function gives where the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrFallback<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted>(craft, fallback));

    /// <summary>This seed with its value crafted, or crafted by the fallback where the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrFallback<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted>(craft, fallback));

    /// <summary>This section with its value crafted, or with what the function gives where the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrFallback<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, Func<TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted, TOutcome>(craft, fallback));

    /// <summary>This section with its value crafted, or crafted by the fallback where the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrFallback<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, ICraft<T, TCrafted> fallback
    ) =>
        origin.Opened(new CraftOrFallbackOpening<T, TCrafted, TOutcome>(craft, fallback));
}
