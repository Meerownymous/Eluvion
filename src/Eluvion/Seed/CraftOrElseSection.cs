using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

/// <summary>A section with its value crafted, or answered from the value it had before where the craft makes its other case.</summary>
public sealed class CraftOrElseSection<T, TFailed, TCase, TOutcome>(
    ISection<T, TOutcome> section,
    ICraft<T, OneOf<T, TFailed>> craft,
    Func<T, TOutcome> craftedAsOutcome,
    Func<T, TCase> answer,
    Func<TCase, TOutcome> caseAsOutcome
) : SectionEnvelope<TOutcome, TOutcome>(
    section.Opened(
        new CraftedOrElseOpening<T, TFailed, TOutcome>(
            craft,
            craftedAsOutcome,
            value =>
                caseAsOutcome(
                    answer(value)
                )
        )
    )
);

/// <summary>A section with its value crafted, or with a case made from the exception where the craft throws it.</summary>
public sealed class CraftOrElseSection<T, TCrafted, TException, TCase, TOutcome>(
    ISection<T, TOutcome> section,
    ICraft<T, TCrafted> craft,
    Func<TCrafted, TOutcome> craftedAsOutcome,
    Func<TException, TCase> failureAsCase,
    Func<TCase, TOutcome> caseAsOutcome
) : SectionEnvelope<TOutcome, TOutcome>(
    section.Opened(
        new SectionCraftOpening<T, TOutcome, TOutcome>(extending =>
            new FailureAsCase<T, TCrafted, TException, TOutcome>(
                extending.Extended(craft),
                craftedAsOutcome,
                failure =>
                    caseAsOutcome(
                        failureAsCase(failure)
                    )
            )
        )
    )
) where TException : Exception;
