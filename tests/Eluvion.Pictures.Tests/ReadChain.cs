using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of the named use case, read from the given source with the docs it holds.</summary>
public sealed class ReadChain(string useCase, string source) : SeedEnvelope<Chain>(
    new AsSeed<Chain>(() =>
        new UseCaseChains(
            [
                CSharpSyntaxTree.ParseText(source)
            ],
            new SourceClassDocs(
                [
                    CSharpSyntaxTree.ParseText(source)
                ]
            )
        )[useCase]
    )
);
