using Tonga.Scalar;

namespace Eluvion.Pictures.Tests;

/// <summary>Scalar of the given value, without its own ToString.</summary>
public sealed class GivenScalar<T>(T held) : ScalarEnvelope<T>(() => held);
