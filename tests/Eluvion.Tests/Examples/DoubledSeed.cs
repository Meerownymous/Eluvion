using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>Seed of a number, doubled.</summary>
public sealed class DoubledSeed(ISeed<int> number) : SeedEnvelope<int>(
    number.Craft(new Doubled())
);
