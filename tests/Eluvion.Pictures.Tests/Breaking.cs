using Eluvion.Effect;
using Eluvion.UseCase;

namespace Eluvion.Pictures.Tests;

/// <summary>Use case with a single effect that throws for every number.</summary>
public sealed class Breaking() : UseCaseEnvelope<int, int>(seed =>
    seed.Effect(
        new AsEffect<int>(_ => throw new InvalidOperationException("broken"))
    )
);
