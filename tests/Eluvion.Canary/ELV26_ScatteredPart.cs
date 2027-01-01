using Eluvion;
using Eluvion.UseCase;

namespace Breaches.ELV26_ScatteredPart;

public sealed record Address(string City);

public sealed class Ordering(ICraft<Ordering.Wish, string> wishAsNumber)
    : UseCaseEnvelope<Ordering.Wish, string>(seed => seed.Craft(wishAsNumber))
{
    public sealed record Wish(Address Home);
}
