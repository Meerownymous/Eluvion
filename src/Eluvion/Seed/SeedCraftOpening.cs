namespace Eluvion.Seed;

/// <summary>A craft to open on a seed, made with the extending of its chain.</summary>
public sealed class SeedCraftOpening<T, TCrafted>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            extendingAsCraft(extending)
        );
}
