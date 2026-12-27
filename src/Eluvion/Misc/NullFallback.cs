using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The result made of a value that a third party handed over, or the fallback where it handed over null.</summary>
// A third-party API answers null.
#pragma warning disable STRICT1026
public sealed class NullFallback<TValue, TResult>(Func<TValue?> value, Func<TValue, TResult> valueAsResult, Func<TResult> fallback)
#pragma warning restore STRICT1026
    : ScalarEnvelope<TResult>(() =>
    {
        var taken = value();
        // A third-party API answers null where it has no value.
#pragma warning disable STRICT1016
        return taken == null ? fallback() : valueAsResult(taken);
#pragma warning restore STRICT1016
    })
    where TValue : notnull;

/// <summary>The value that a third party handed over, or the fallback where it handed over null.</summary>
// A third-party API answers null.
#pragma warning disable STRICT1026
public sealed class NullFallback<TValue>(Func<TValue?> value, Func<TValue> fallback)
#pragma warning restore STRICT1026
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue, TValue>(value, taken => taken, fallback)
    )
    where TValue : notnull;
