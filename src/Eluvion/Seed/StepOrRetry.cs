namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed, with its value crafted, tried up to the given number of times if the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrRetry<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(new CraftOrRetryOpening<T, TCrafted>(craft, attempts));

    /// <summary>This seed, with the effect applied to its value, tried up to the given number of times if the effect throws.</summary>
    public static ISeed<T> EffectOrRetry<T>(
        this ISeed<T> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(new EffectOrRetryOpening<T>(effect, attempts));

    /// <summary>This section, with its value crafted, tried up to the given number of times if the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrRetry<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(new CraftOrRetryOpening<T, TCrafted, TOutcome>(craft, attempts));

    /// <summary>This section, with the effect applied to its value, tried up to the given number of times if the effect throws.</summary>
    public static ISection<T, TOutcome> EffectOrRetry<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(new EffectOrRetryOpening<T, TOutcome>(effect, attempts));
}
