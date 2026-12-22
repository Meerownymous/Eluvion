using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tests;

/// <summary>The parts of the class that a creation of a Kept means in code using Steps, among the given source and a library.</summary>
public sealed class FoundDeclarations(string made, string source, string library) : SeedEnvelope<IReadOnlyList<TypeDeclarationSyntax>>(
    new AsSeed<IReadOnlyList<TypeDeclarationSyntax>>(() =>
    {
        var compiled = new SourceCompilation(
            "App",
            new ParsedSources(
                [
                    source,
                    $"using Steps; namespace App; public sealed class Keeping(Store repo) : UseCaseEnvelope<Post>({made});"
                ]
            ),
            new SourceCompilation(
                "Library",
                new ParsedSources([library])
            ).Value()
        ).Value();
        return new ClassPartsAnswer(compiled)
            .Of(
                new SourceNodes<ObjectCreationExpressionSyntax>(compiled.SyntaxTrees)
                    .Single()
            );
    })
)
{
    /// <summary>The parts of the class that new Kept(repo) means in code using Steps, among the given source and a library.</summary>
    public FoundDeclarations(string source, string library) : this("new Kept(repo)", source, library)
    { }
}
