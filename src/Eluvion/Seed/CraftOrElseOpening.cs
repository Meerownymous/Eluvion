using Eluvion.Craft;
using Eluvion.Opening;
using OneOf;

namespace Eluvion.Seed;

/// <summary>Craft to open on a section, with an answer made from its input if it returns its other case.</summary>
public sealed class CraftOrElseOpening<T, TFailed, TAnswer, TOutcome>(
    ICraft<T, OneOf<T, TFailed>> craft,
    Func<T, TOutcome> craftedAsOutcome,
    Func<T, TAnswer> valueAsAnswer,
    Func<TAnswer, TOutcome> answerAsOutcome
) : OpeningEnvelope<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>((origin, extending) =>
    origin.Craft(
        Answered(
            extending.Extended(craft),
            craftedAsOutcome,
            value =>
                answerAsOutcome(
                    valueAsAnswer(value)
                )
        )
    )
)
{
    private static AsCraft<T, TOutcome> Answered(
        ICraft<T, OneOf<T, TFailed>> extended, Func<T, TOutcome> craftedAsOutcome, Func<T, TOutcome> valueAsOutcome
    ) =>
        new(async (value, cancel) =>
            (await extended.Yield(value, cancel))
                .Match(
                    craftedAsOutcome,
                    _ => valueAsOutcome(value)
                )
        );
}
