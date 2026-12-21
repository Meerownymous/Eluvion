using Eluvion.Craft;
using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, crafting its value with one of two crafts, the one the condition picks.</summary>
public sealed class CraftBranchOpening<T, TCrafted>(
    Func<bool> condition,
    ICraft<T, TCrafted> onTrue,
    ICraft<T, TCrafted> onFalse
) : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Plain(ISeed<T> origin) =>
        origin.Craft(
            new CraftBranch<T, TCrafted>(condition, onTrue, onFalse)
        );

    public ISeed<TCrafted> Watched(ISeed<T> origin, IRecording recording) =>
        new CraftBranchOpening<T, TCrafted>(
            condition,
            new WatchedCraft<T, TCrafted>(onTrue, recording),
            new WatchedCraft<T, TCrafted>(onFalse, recording)
        ).Plain(
            new WatchedSeed<T>(origin, recording)
        );
}
