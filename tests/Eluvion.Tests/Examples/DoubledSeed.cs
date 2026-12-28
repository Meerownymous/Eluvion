using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>A seed of a number, doubled.</summary>
public sealed class DoubledSeed(ISeed<int> number) : SeedEnvelope<int>(
    number.Craft(new Doubled())
);
