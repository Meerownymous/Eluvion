using Eluvion.Craft;
using OneOf;

namespace Eluvion.Seed;

/// <summary>A seed with its value crafted, or with a case made from the exception where the craft throws it.</summary>
public sealed class CraftOrElseSeed<T, TCrafted, TException, TCase>(
    ISeed<T> origin,
    ICraft<T, TCrafted> craft,
    Func<TException, TCase> failureAsCase
) : SeedEnvelope<OneOf<TCrafted, TCase>>(
    origin.Opened(
        new SeedCraftOpening<T, OneOf<TCrafted, TCase>>(extending =>
            new FailureAsCase<T, TCrafted, TException, OneOf<TCrafted, TCase>>(
                extending.Extended(craft),
                OneOf<TCrafted, TCase>.FromT0,
                failure => failureAsCase(failure)
            )
        )
    )
) where TException : Exception;
