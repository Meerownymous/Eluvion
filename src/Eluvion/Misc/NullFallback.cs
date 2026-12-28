using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The result made of a value that a third party handed over, or the fallback where it handed over null.</summary>
// A third-party API answers null.
#pragma warning disable SNIP1026_NullableSignature
public sealed class NullFallback<TValue, TResult>(Func<TValue?> value, Func<TValue, TResult> valueAsResult, Func<TResult> fallback)
#pragma warning restore SNIP1026_NullableSignature
    : ScalarEnvelope<TResult>(() =>
    {
        var taken = value();
#pragma warning disable SNIP1016_NullLiteral
        return taken == null ? fallback() : valueAsResult(taken);
#pragma warning restore SNIP1016_NullLiteral
    })
    where TValue : notnull;

/// <summary>The value that a third party handed over, or the fallback where it handed over null.</summary>
// A third-party API answers null.
#pragma warning disable SNIP1026_NullableSignature
public sealed class NullFallback<TValue>(Func<TValue?> value, Func<TValue> fallback)
#pragma warning restore SNIP1026_NullableSignature
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue, TValue>(value, taken => taken, fallback)
    )
    where TValue : notnull;
