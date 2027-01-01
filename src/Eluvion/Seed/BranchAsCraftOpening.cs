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

public static partial class SeedSmarts
{
    /// <summary>This seed, with its value transformed by one of two crafts, chosen by the condition at every yield.</summary>
    public static ISeed<TCrafted> Branch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        Func<bool> condition,
        ICraft<TSeed, TCrafted> onTrue,
        ICraft<TSeed, TCrafted> onFalse
    ) =>
        origin.Opened(new BranchAsCraftOpening<TSeed, TCrafted>(condition, onTrue, onFalse));
}
