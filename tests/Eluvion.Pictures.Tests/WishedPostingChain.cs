using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of a posting that begins at the seed of its wish.</summary>
public sealed class WishedPostingChain() : SeedEnvelope<Chain>(
    new ReadChain("Posting", USE_CASE)
)
{
    private const string USE_CASE = """
        public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed =>
            seed.Craft(new WishAsPost())
                .Effect(new InRepo<Post>(repo))
        )
        {
            public sealed record Wish(string Text);
        }
        """;
}
