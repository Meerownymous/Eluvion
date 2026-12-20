using Eluvion.Reversible;
using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>A section on a number that is booked in a ledger first, and taken out of it where a later step fails.</summary>
public sealed class BookedSeed(int number, IList<string> ledger) : ReversibleSeedEnvelope<int, int>(
    new OpenedReversibleSeed<int, int>(
        new AsSeed<int>(number),
        new AsReversible<int>(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(ledger, "book"),
                new InOrder<int>(ledger, "unbook")
            )
    )
);
