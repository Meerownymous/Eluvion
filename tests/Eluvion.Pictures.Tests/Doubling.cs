using Eluvion.UseCase;

namespace Eluvion.Pictures.Tests;

/// <summary>Use case that doubles a number.</summary>
public sealed class Doubling() : UseCaseEnvelope<int, int>(seed =>
    seed.Craft(new Doubled())
);
