using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>The doubling of the number wished for, as one chain from the number to twice its value.</summary>
public sealed class NumberDoubling() : UseCaseEnvelope<int, int>(seed =>
    seed.Craft(new Doubled())
);
