using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, crafting its value with one of two crafts, the one the condition picks.</summary>
public sealed class BranchAsCraftOpening<T, TCrafted>(
    Func<bool> condition,
    ICraft<T, TCrafted> onTrue,
    ICraft<T, TCrafted> onFalse
) : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            new BranchAsCraft<T, TCrafted>(
                condition,
                extending.Extended(onTrue),
                extending.Extended(onFalse)
            )
        );
}
