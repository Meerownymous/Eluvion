using Eluvion.Effect;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>A use case whose only step throws.</summary>
public sealed class Breaking() : SeedEnvelope<int>(
    7.AsSeed().Effect(
        new AsEffect<int>(_ => throw new InvalidOperationException("broken"))
    )
);
