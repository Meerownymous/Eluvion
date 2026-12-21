using Tonga.Scalar;

namespace Eluvion.Pictures.Tests;

/// <summary>A scalar of the given value that writes nothing of its own.</summary>
public sealed class BoxedScalar<T>(T held) : ScalarEnvelope<T>(() => held);
