using Eluvion.Craft;
using Eluvion.Opening;
using OneOf;

namespace Eluvion.Seed;

/// <summary>Craft to open on a section, with an answer made from its input and its other case if it returns that case.</summary>
public sealed class CraftOrElseOpening<T, TFailed, TAnswer, TOutcome>(
    ICraft<T, OneOf<T, TFailed>> craft,
    Func<T, TOutcome> craftedAsOutcome,
    Func<T, TFailed, TAnswer> failedAsAnswer,
    Func<TAnswer, TOutcome> answerAsOutcome
) : OpeningEnvelope<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>((origin, extending) =>
    origin.Craft(
        Answered(
            extending.Extended(craft),
            craftedAsOutcome,
            (value, failed) =>
                answerAsOutcome(
                    failedAsAnswer(value, failed)
                )
        )
    )
)
{
    private static AsCraft<T, TOutcome> Answered(
        ICraft<T, OneOf<T, TFailed>> extended, Func<T, TOutcome> craftedAsOutcome, Func<T, TFailed, TOutcome> failedAsOutcome
    ) =>
        new(async (value, cancel) =>
            (await extended.Yield(value, cancel))
                .Match(
                    craftedAsOutcome,
                    failed => failedAsOutcome(value, failed)
                )
        );
}
