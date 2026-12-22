using Eluvion.Reversible;

namespace Eluvion.Tests.Examples;

/// <summary>A number booked in a ledger, with the way back that notes it as taken out.</summary>
public sealed class BookedValue(int number, IList<string> ledger) : ReachedValueEnvelope<int>(
    new AsReachedValue<int>(
        number,
        new WrittenLine(ledger, "unbook")
    )
);
