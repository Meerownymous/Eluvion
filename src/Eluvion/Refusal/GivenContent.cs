using Eluvion.Misc;
using Tonga.Scalar;

namespace Eluvion.Refusal;

/// <summary>Content of a refusal, or a <see cref="NullArrivedException"/> if the refusal was never given one.</summary>
public sealed class GivenContent<T>(T content) : ScalarEnvelope<T>(
    new NoNull<T>(() => content)
)
    where T : notnull;
