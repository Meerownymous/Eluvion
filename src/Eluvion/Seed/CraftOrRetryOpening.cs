using Eluvion.Craft;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Craft to open on a seed, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted>(ICraft<T, TCrafted> craft, int attempts)
    : OpeningEnvelope<ISeed<T>, ISeed<TCrafted>>((origin, extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    );

/// <summary>Craft to open on a section, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted, TOutcome>(ICraft<T, TCrafted> craft, int attempts)
    : OpeningEnvelope<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>((origin, extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        )
    );

public static partial class SeedSmarts
{
    /// <summary>This seed, with its value crafted, tried up to the given number of times if the craft throws.</summary>
    public static ISeed<TCrafted> CraftOrRetry<T, TCrafted>(
        this ISeed<T> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(new CraftOrRetryOpening<T, TCrafted>(craft, attempts));

    /// <summary>This section, with its value crafted, tried up to the given number of times if the craft throws.</summary>
    public static ISection<TCrafted, TOutcome> CraftOrRetry<T, TCrafted, TOutcome>(
        this ISection<T, TOutcome> origin, ICraft<T, TCrafted> craft, int attempts
    ) =>
        origin.Opened(new CraftOrRetryOpening<T, TCrafted, TOutcome>(craft, attempts));
}
