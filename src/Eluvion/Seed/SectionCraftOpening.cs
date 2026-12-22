namespace Eluvion.Seed;

/// <summary>A craft to open on a section, made with the extending of its chain.</summary>
public sealed class SectionCraftOpening<T, TCrafted, TOutcome>(Func<IExtending, ICraft<T, TCrafted>> extendingAsCraft)
    : IOpening<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>
{
    public ISection<TCrafted, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            extendingAsCraft(extending)
        );
}
