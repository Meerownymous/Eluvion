using Eluvion.Reversible;

namespace Eluvion.Tests.Examples;

/// <summary>A reversible section on a verified number that is booked in a ledger first, and taken out of it where a later step fails.</summary>
public sealed class BookedSection(int number, IList<string> ledger) : ReversibleSectionEnvelope<int, int, string>(
    new VerifiedNumberSection(number)
        .Reversible(new Kept<ReversalFailure<int>>())
        .Effect(
            new InOrder<int>(ledger, "book"),
            new InOrder<int>(ledger, "unbook")
        )
);
