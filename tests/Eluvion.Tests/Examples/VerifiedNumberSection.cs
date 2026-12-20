using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>A section on a number, refusing one below zero.</summary>
public sealed class NegativeRefusingSection(int number) : SectionEnvelope<int, string>(
    new AsSeed<int>(number)
        .VerifiedAgainst(new Negative())
);
