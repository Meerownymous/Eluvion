using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>The sign of the number wished for, refused as negative below zero.</summary>
public sealed class NumberSigning() : UseCaseEnvelope<int, string>(seed =>
    seed.VerifiedAgainst(new Negative())
        .Craft(
            new AsCraft<int, string>(_ => "positive")
        )
);
