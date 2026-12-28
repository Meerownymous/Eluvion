using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The value a third party handed over, or a <see cref="NullArrivedException"/> where none came.</summary>
// A third-party API answers null.
#pragma warning disable SNIP1026_NullableSignature
public sealed class NoNull<TValue>(Func<TValue?> value)
#pragma warning restore SNIP1026_NullableSignature
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue>(value, () => throw new NullArrivedException(typeof(TValue)))
    )
    where TValue : notnull;
