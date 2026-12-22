using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of each class of the given sources by its bare name, and an empty doc for a class that has none.</summary>
public sealed class ClassDocs(Compilation sources) : MapEnvelope<string, Doc>(
    new BackFalling<string, Doc>(
        new FirstPairMap<string, Doc>(() =>
            Smarts(sources.SyntaxTrees)
                .Concat(
                    Classes(sources)
                )
        ),
        _ => new Doc()
    )
)
{
    private static IEnumerable<IPair<string, Doc>> Classes(Compilation sources) =>
        new SourceNodes<TypeDeclarationSyntax>(sources.SyntaxTrees)
            .AsMapped(declared =>
                new AsPair<string, Doc>(
                    declared.Identifier.Text,
                    () =>
                        new DeclarationDoc(
                            new ClassPartsAnswer(sources)
                                .Of(declared)
                        ).Value()
                )
            );

    // the smart that makes a seed of a value stands for the seed it makes
    private static IEnumerable<IPair<string, Doc>> Smarts(IEnumerable<SyntaxTree> trees) =>
        new SourceNodes<MethodDeclarationSyntax>(trees)
            .AsFiltered(method => method.Identifier.Text == "AsSeed" && method.ParameterList.Parameters.Count == 1)
            .AsFiltered(method =>
                new SummaryWords(method)
                    .Any()
            ).AsMapped(method =>
                new AsPair<string, Doc>(
                    ".AsSeed()",
                    new DeclarationDoc(
                        [method],
                        new AsText(() => $"{method.Identifier}{method.TypeParameterList}{new UnindentedCode(method.ParameterList).Str()}")
                    ).Value
                )
            );
}
