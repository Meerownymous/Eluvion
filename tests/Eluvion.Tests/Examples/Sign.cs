using Eluvion.Craft;
using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>"negative" for a number below nought, "positive" otherwise, from a section the envelope finishes.</summary>
public sealed class Sign(int number) : SeedEnvelope<string>(
    new AsSeed<int>(number)
        .VerifiedAgainst(new Negative())
        .Craft(
            new AsCraft<int, string>(_ => "positive")
        )
);
