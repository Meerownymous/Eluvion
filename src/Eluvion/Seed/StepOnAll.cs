namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed, with the effect applied to every value even if some fail, and all failures thrown after the last one.</summary>
    public static ISeed<IEnumerable<T>> AllAttempted<T>(this ISeed<IEnumerable<T>> origin, IEffect<T> effect) =>
        origin.Opened(new AllAttemptedOpening<T>(effect));

    /// <summary>This section, with the effect applied to every value even if some fail, and all failures thrown after the last one.</summary>
    public static ISection<IEnumerable<T>, TOutcome> AllAttempted<T, TOutcome>(
        this ISection<IEnumerable<T>, TOutcome> origin, IEffect<T> effect
    ) =>
        origin.Opened(new AllAttemptedOpening<T, TOutcome>(effect));
}
