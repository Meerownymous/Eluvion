using Eluvion;
using Eluvion.UseCase;

namespace Breaches.ELV28_StoredRecord;

public sealed class Order(string cardNumber)
{
    public string CardNumber() => cardNumber;
}

public sealed class OrderByTitle(ICraft<string, Order> titleAsOrder)
    : UseCaseEnvelope<string, Order>(seed => seed.Craft(titleAsOrder));
