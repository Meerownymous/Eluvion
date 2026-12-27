using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed.Failure;

/// <summary>A craft to open on a seed, whose exception becomes the other case of its outcome.</summary>
public sealed class CraftOrElseOpening<T, TCrafted, TException, TCase>(
    ICraft<T, TCrafted> craft,
    Func<TException, TCase> failureAsCase
) : IOpening<ISeed<T>, ISeed<OneOf<TCrafted, TCase>>>
    where TException : Exception
{
    public ISeed<OneOf<TCrafted, TCase>> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, TCase>>(
                extending.Extended(craft),
                OneOf<TCrafted, TCase>.FromT0,
                failure =>
                    failureAsCase(failure)
            )
        );
}

/// <summary>A craft to open on a section, whose exception becomes a case of its outcome.</summary>
public sealed class CraftOrElseOpening<T, TCrafted, TException, TCase, TOutcome>(
    ICraft<T, TCrafted> craft,
    Func<TCrafted, TOutcome> craftedAsOutcome,
    Func<TException, TCase> failureAsCase,
    Func<TCase, TOutcome> caseAsOutcome
) : IOpening<ISection<T, TOutcome>, ISection<TOutcome, TOutcome>>
    where TException : Exception
{
    public ISection<TOutcome, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            new FailureAsCase<T, TCrafted, TException, TOutcome>(
                extending.Extended(craft),
                craftedAsOutcome,
                failure =>
                    caseAsOutcome(
                        failureAsCase(failure)
                    )
            )
        );
}
