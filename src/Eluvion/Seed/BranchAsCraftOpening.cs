using Eluvion.Craft;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Branch to open on a seed, which transforms its value with one of two crafts, chosen by the condition.</summary>
public sealed class BranchAsCraftOpening<T, TCrafted>(
    Func<bool> condition,
    ICraft<T, TCrafted> onTrue,
    ICraft<T, TCrafted> onFalse
) : OpeningEnvelope<ISeed<T>, ISeed<TCrafted>>((origin, extending) =>
    origin.Craft(
        new BranchAsCraft<T, TCrafted>(
            condition,
            extending.Extended(onTrue),
            extending.Extended(onFalse)
        )
    )
);
