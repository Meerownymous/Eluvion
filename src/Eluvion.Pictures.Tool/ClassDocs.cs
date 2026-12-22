using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of each class by its bare name, empty where it has none, and of the AsSeed that the smarts document first.</summary>
public sealed class ClassDocs(IEnumerable<SyntaxTree> smarts, Compilation sources) : MapEnvelope<string, Doc>(
    new BackFalling<string, Doc>(
        new FirstPairMap<string, Doc>(() =>
            Smarts(smarts)
                .Concat(
                    Classes(sources)
                )
        ),
        _ => new Doc()
    )
)
{
    /// <summary>The doc of each class of the given sources, and of the smart among them that makes a seed.</summary>
    public ClassDocs(Compilation sources) : this(sources.SyntaxTrees, sources)
    { }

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
