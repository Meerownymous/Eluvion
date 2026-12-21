using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of a tagging laid out by the layout rules, broken at every call.</summary>
public sealed class LaidTaggingChain() : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChains(
            [
                CSharpSyntaxTree.ParseText(
                    """
                    public sealed class Tagging(Wish wish, IBranch branch) : SeedEnvelope<Tag>(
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
                    """
                )
            ],
            new SourceClassDocs([])
        ).All()["Tagging"]
    )
);
