using Tonga.Scalar;

namespace Eluvion.Watch;

/// <summary>The given value as a passage keeps it, an empty text in the place of none.</summary>
public sealed class Boxed<T>(T value) : ScalarEnvelope<object>(() =>
    value is { } some ? some : string.Empty
);
