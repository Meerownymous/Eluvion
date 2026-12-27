using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>The value a third party handed over, or a <see cref="NullArrivedException"/> where none came.</summary>
public sealed class NoNull<TValue>(Func<TValue?> value)
    : ScalarEnvelope<TValue>(
        new NullFallback<TValue>(value, () => throw new NullArrivedException(typeof(TValue)))
    )
    where TValue : notnull;
