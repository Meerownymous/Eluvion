using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>Result made from a third party's value, or the fallback if that value is null.</summary>
// A third-party API can return null.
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

/// <summary>Value from a third party, or the fallback if it is null.</summary>
// A third-party API can return null.
#pragma warning disable SNIP1026_NullableSignature
public sealed class NullFallback<TValue>(Func<TValue?> value, Func<TValue> fallback)
#pragma warning restore SNIP1026_NullableSignature
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue, TValue>(value, taken => taken, fallback)
    )
    where TValue : notnull;
