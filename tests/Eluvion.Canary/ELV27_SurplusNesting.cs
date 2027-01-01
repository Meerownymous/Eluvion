using Eluvion;
using Eluvion.UseCase;

namespace Breaches.ELV27_SurplusNesting;

public sealed class Ordering(ICraft<Ordering.Wish, string> wishAsNumber)
    : UseCaseEnvelope<Ordering.Wish, string>(seed => seed.Craft(wishAsNumber))
{
    public sealed record Wish(string Title);

    public sealed record SoldOut(string Title);
}
