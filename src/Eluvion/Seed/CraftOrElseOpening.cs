using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

/// <summary>Craft to open on a section, with an answer made from its input if it returns its other case.</summary>
public sealed class CraftOrElseOpening<T, TFailed, TAnswer, TOutcome>(
    ICraft<T, OneOf<T, TFailed>> craft,
    Func<T, TOutcome> craftedAsOutcome,
    Func<T, TAnswer> valueAsAnswer,
    Func<TAnswer, TOutcome> answerAsOutcome
) : IOpening<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>
{
    public ISection<TOutcome, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            Answered(
                extending.Extended(craft)
            )
        );

    private AsCraft<T, TOutcome> Answered(ICraft<T, OneOf<T, TFailed>> extended) =>
        new(async (value, cancel) =>
            (await extended.Yield(value, cancel))
                .Match(
                    craftedAsOutcome,
                    _ =>
                        answerAsOutcome(
                            valueAsAnswer(value)
                        )
                )
        );
}
