using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>Effect to open on a seed of many values, attempted on every value even if some fail.</summary>
public sealed class AllAttemptedOpening<T>(IEffect<T> effect) : IOpening<ISeed<IEnumerable<T>>, ISeed<IEnumerable<T>>>
{
    public ISeed<IEnumerable<T>> Opened(ISeed<IEnumerable<T>> origin, IExtending extending) =>
        origin.Effect(
            new AllAttempted<T>(
                extending.Extended(effect)
            )
        );
}

/// <summary>Effect to open on a section with many values, attempted on every value even if some fail.</summary>
public sealed class AllAttemptedOpening<T, TOutcome>(IEffect<T> effect)
    : IOpening<ISection<IEnumerable<T>, TOutcome>, ISection<IEnumerable<T>, TOutcome>>
{
    public ISection<IEnumerable<T>, TOutcome> Opened(
        ISection<IEnumerable<T>, TOutcome> origin, IExtending extending
    ) =>
        origin.Effect(
            new AllAttempted<T>(
                extending.Extended(effect)
            )
        );
}
