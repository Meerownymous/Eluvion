using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>Section on a number that refuses one below zero.</summary>
public sealed class VerifiedNumberSection(int number) : SectionEnvelope<int, string>(
    new AsSeed<int>(number)
        .VerifiedAgainst(new Negative())
);
