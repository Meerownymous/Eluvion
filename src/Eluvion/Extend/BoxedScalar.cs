using Tonga.Scalar;

namespace Eluvion.Extend;

/// <summary>The given value as a passage keeps it, an empty text in the place of none.</summary>
public sealed class BoxedScalar<T>(T value) : ScalarEnvelope<object>(() =>
    // the compiler holds a value of an open type possibly null
    value is { } some ? some : string.Empty
);
