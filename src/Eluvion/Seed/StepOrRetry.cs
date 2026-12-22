using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    /// <summary>This seed with its value crafted, in as many attempts as given where the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrRetry<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(
            new SeedCraftOpening<T, TCrafted>(extending =>
                new Retrying<T, TCrafted>(
                    extending.Extended(craft),
                    attempts
                )
            )
        );

    /// <summary>This seed with the effect applied to its value, in as many attempts as given where the effect throws.</summary>
    public static ISeed<T> EffectOrRetry<T>(
        this ISeed<T> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(
            new SeedEffectOpening<T>(extending =>
                new Retrying<T>(
                    extending.Extended(effect),
                    attempts
                )
            )
        );

    /// <summary>This section with its value crafted, in as many attempts as given where the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrRetry<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(
            new SectionCraftOpening<T, TCrafted, TOutcome>(extending =>
                new Retrying<T, TCrafted>(
                    extending.Extended(craft),
                    attempts
                )
            )
        );

    /// <summary>This section with the effect applied to its value, in as many attempts as given where the effect throws.</summary>
    public static ISection<T, TOutcome> EffectOrRetry<T, TOutcome>(
        this ISection<T, TOutcome> origin, IEffect<T> effect, int attempts
    ) =>
        origin.Opened(
            new SectionEffectOpening<T, TOutcome>(extending =>
                new Retrying<T>(
                    extending.Extended(effect),
                    attempts
                )
            )
        );
}
