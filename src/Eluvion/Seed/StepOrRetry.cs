namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed with its value crafted, in as many attempts as given where the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrRetry<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        new CraftOrRetrySeed<T, TCrafted>(origin, craft, attempts);

    /// <summary>This seed with the effect applied to its value, in as many attempts as given where the effect throws.</summary>
    public static ISeed<T> EffectOrRetry<T>(
        this ISeed<T> origin, IEffect<T> effect, int attempts
    ) =>
        new EffectOrRetrySeed<T>(origin, effect, attempts);

    /// <summary>This section with its value crafted, in as many attempts as given where the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrRetry<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        new CraftOrRetrySection<T, TCrafted, TOutcome>(origin, craft, attempts);

    /// <summary>This section with the effect applied to its value, in as many attempts as given where the effect throws.</summary>
    public static ISection<T, TOutcome> EffectOrRetry<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<T> effect, int attempts
    ) =>
        new EffectOrRetrySection<T, TOutcome>(origin, effect, attempts);
}
