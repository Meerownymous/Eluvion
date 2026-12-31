using Eluvion.Craft;
using Eluvion.Opening;
using OneOf;

namespace Eluvion.Seed.Failure;

/// <summary>Craft to open on a seed, whose exception becomes the other case of its outcome.</summary>
public sealed class CraftOrElseOpening<T, TCrafted, TException, TCase>(
    ICraft<T, TCrafted> craft,
    Func<TException, TCase> failureAsCase
) : OpeningEnvelope<ISeed<T>, ISeed<OneOf<TCrafted, TCase>>>((origin, extending) =>
    origin.Craft(
        new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, TCase>>(
            extending.Extended(craft),
            OneOf<TCrafted, TCase>.FromT0,
            failure =>
                failureAsCase(failure)
        )
    )
)
    where TException : Exception;

/// <summary>Craft to open on a section, whose exception becomes a case of its outcome.</summary>
public sealed class CraftOrElseOpening<T, TCrafted, TException, TCase, TOutcome>(
    ICraft<T, TCrafted> craft,
    Func<TCrafted, TOutcome> craftedAsOutcome,
    Func<TException, TCase> failureAsCase,
    Func<TCase, TOutcome> caseAsOutcome
) : OpeningEnvelope<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>((origin, extending) =>
    origin.Craft(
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
    where TException : Exception;
