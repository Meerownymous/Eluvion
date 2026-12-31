using Eluvion;
using Eluvion.UseCase;

namespace Breaches.ELV25_ForeignRecord;

public sealed record Order(string Title);

public sealed class OrderByTitle(ICraft<string, Order> titleAsOrder)
    : UseCaseEnvelope<string, Order>(seed => seed.Craft(titleAsOrder));
