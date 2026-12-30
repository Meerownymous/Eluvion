using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Chain of a tagging formatted by the layout rules, with a line break at every call.</summary>
public sealed class LaidTaggingChain() : SeedEnvelope<Chain>(
    new ReadChain("Tagging", USE_CASE)
)
{
    private const string USE_CASE = """
        public sealed class Tagging(Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(
            new Tagged(wish.PostId)
                .AsSeed()
                .VerifiedAgainst(
                    new UnknownPost(branch, wish.PostId),
                    new UnlabelledTag(wish)
                )
                .Effect(
                    new InBranch<Tag>(branch)
                )
        );
        """;
}
