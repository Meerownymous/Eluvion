using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>Use case that doubles a number in one chain.</summary>
public sealed class NumberDoubling() : UseCaseEnvelope<int, int>(seed =>
    seed.Craft(new Doubled())
);
