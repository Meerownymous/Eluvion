using Eluvion.Craft;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>The count of pieces a wish asks for, written as text.</summary>
public sealed class PieceCounting() : UseCaseEnvelope<PieceCounting.Wish, string>(seed =>
    seed.Craft(
        new AsCraft<Wish, string>(wish => $"{wish.Count} {wish.Product}")
    )
)
{
    /// <summary>A wish for some pieces of one product.</summary>
    public sealed record Wish(string Product, int Count);
}
