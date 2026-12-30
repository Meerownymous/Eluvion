using Eluvion.Reversible;

namespace Eluvion.Tests.Examples;

/// <summary>Reversible section on a verified number, which is first booked in a ledger and taken out again if a later step fails.</summary>
public sealed class BookedSection(int number, IList<string> ledger) : ReversibleSectionEnvelope<int, int, string>(
    new VerifiedNumberSection(number)
        .Reversible(new Kept<ReversalFailure<int>>())
        .Effect(new InOrder<int>(ledger, "book"), new InOrder<int>(ledger, "unbook"))
);
