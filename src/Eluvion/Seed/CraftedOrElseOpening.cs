using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

/// <summary>A craft to open on a section, whose other case gives way to an answer from the value it took.</summary>
public sealed class CraftedOrElseOpening<T, TFailed, TOutcome>(
    ICraft<T, OneOf<T, TFailed>> craft,
    Func<T, TOutcome> crafted,
    Func<T, TOutcome> answer
) : IOpening<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>
{
    public ISection<TOutcome, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            Answered(
                extending.Extended(craft)
            )
        );

    private AsCraft<T, TOutcome> Answered(ICraft<T, OneOf<T, TFailed>> extended) =>
        new(async value =>
            (await extended.Yield(value))
                .Match(crafted, _ => answer(value))
        );
}
