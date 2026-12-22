using Eluvion.Effect;
using Eluvion.UseCase;

namespace Eluvion.Pictures.Tests;

/// <summary>A use case whose one effect breaks on every number wished for.</summary>
public sealed class Breaking() : UseCaseEnvelope<int, int>(seed =>
    seed.Effect(
        new AsEffect<int>(_ => throw new InvalidOperationException("broken"))
    )
);
