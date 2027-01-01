using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Chain of a tagging that opens its own branch in front of its steps.</summary>
public sealed class BranchOpeningChain() : SeedEnvelope<Chain>(
    new ReadChain("Tagging", USE_CASE)
)
{
    private const string USE_CASE = """
        public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity => branch.Save(entity));
        public sealed class Tagging(IMemorizing memory) : UseCaseEnvelope<Wish, Tag>(seed =>
        {
            var branch = memory.NewBranch();
            return seed.Craft(new WishAsTag()).Effect(new InBranch<Tag>(branch));
        });
        """;
}
