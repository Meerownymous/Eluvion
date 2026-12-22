namespace Eluvion.Seed;

/// <summary>An effect to open on a section, made with the extending of its chain.</summary>
public sealed class SectionEffectOpening<T, TOutcome>(Func<IExtending, IEffect<T>> extendingAsEffect)
    : IOpening<ISection<T, TOutcome>, ISection<T, TOutcome>>
{
    public ISection<T, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Effect(
            extendingAsEffect(extending)
        );
}
