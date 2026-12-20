using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>A section on a number, verified against one below zero.</summary>
public sealed class VerifiedNumberSection(int number) : SectionEnvelope<int, string>(
    new AsSeed<int>(number)
        .VerifiedAgainst(new Negative())
);
