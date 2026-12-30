using Tonga.Scalar;

namespace Eluvion.Watch;

/// <summary>Value as a passage keeps it, with an empty text in place of null.</summary>
public sealed class Boxed<T>(T value) : ScalarEnvelope<object>(() =>
    value is { } some ? some : string.Empty
);
