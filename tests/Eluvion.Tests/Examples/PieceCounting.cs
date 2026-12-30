using Eluvion.Craft;
using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>Use case that writes the count and the product of a wish as text.</summary>
public sealed class PieceCounting() : UseCaseEnvelope<PieceCounting.Wish, string>(seed =>
    seed.Craft(new AsCraft<Wish, string>(wish => $"{wish.Count} {wish.Product}"))
)
{
    /// <summary>Wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
