using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>Value from a third party, or a <see cref="NullArrivedException"/> if it is null.</summary>
// A third-party API can return null.
#pragma warning disable SNIP1026_NullableSignature
public sealed class NoNull<TValue>(Func<TValue?> value)
#pragma warning restore SNIP1026_NullableSignature
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue>(value, () => throw new NullArrivedException(typeof(TValue)))
    )
    where TValue : notnull;
