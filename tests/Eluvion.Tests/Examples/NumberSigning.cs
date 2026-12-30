using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>Use case that tells the sign of a number, and refuses one below zero as negative.</summary>
public sealed class NumberSigning() : UseCaseEnvelope<int, string>(seed =>
    seed.VerifiedAgainst(new Negative())
        .Craft(new AsCraft<int, string>(_ => "positive"))
);
