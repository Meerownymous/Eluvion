using Eluvion.UseCase;

namespace Eluvion.Pictures.Tests;

/// <summary>The doubling of the number wished for.</summary>
public sealed class Doubling() : UseCaseEnvelope<int, int>(seed =>
    seed.Craft(new Doubled())
);
