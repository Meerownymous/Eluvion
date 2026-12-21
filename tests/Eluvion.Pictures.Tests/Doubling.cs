using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>A use case that doubles the given number.</summary>
public sealed class Doubling(int number) : SeedEnvelope<int>(
    number.AsSeed()
        .Craft(new Doubled())
);
