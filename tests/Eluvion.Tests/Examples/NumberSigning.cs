using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>The sign of a number, refused as negative below zero.</summary>
public sealed class NumberSigning(int number) : UseCaseEnvelope<string>(
    new AsSeed<int>(number)
        .VerifiedAgainst(new Negative())
        .Craft(
            new AsCraft<int, string>(_ => "positive")
        )
);
