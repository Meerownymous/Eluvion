using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of a posting that is verified against a blank post and a held title.</summary>
public sealed class VerifiedPostingChain() : SeedEnvelope<Chain>(
    new ReadChain("Posting", USE_CASE)
)
{
    private const string USE_CASE = """
        public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(
            wish.AsSeed()
                .Craft(new WishAsPost())
                .VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish))
                .Effect(new InRepo<Post>(repo))
        );
        """;
}
