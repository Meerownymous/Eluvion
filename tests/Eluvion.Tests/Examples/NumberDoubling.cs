using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>The doubling of a number, as one chain from the number to twice its value.</summary>
public sealed class NumberDoubling(int number) : UseCaseEnvelope<int>(
    new AsSeed<int>(number)
        .Craft(new Doubled())
);
