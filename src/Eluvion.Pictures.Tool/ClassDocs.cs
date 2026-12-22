using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of the class that a name means, plain or with its arguments, and an empty doc for a class that has none.</summary>
public sealed class ClassDocs(IEnumerable<SyntaxTree> trees, IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations) : MapEnvelope<string, Doc>(
    new BackFalling<string, Doc>(
        new FirstPairMap<string, Doc>(() =>
            Classes(declarations)
                .Concat(
                    Smarts(trees)
                )
        ),
        written =>
            new DeclarationDoc(
                new NearestClassAnswer(declarations)
                    .Of(
                        SyntaxFactory.ParseTypeName(written)
                    )
            ).Value()
    )
)
{
    /// <summary>The docs of the given sources as code in a namespace means them, the nearest class first.</summary>
    public ClassDocs(IEnumerable<SyntaxTree> trees, string codeNamespace) : this(
        trees,
        new NearestDeclarations(
            new SourceDeclarations(trees),
            codeNamespace
        )
    )
    { }

    /// <summary>The docs of the given sources as code outside of every namespace means them.</summary>
    public ClassDocs(IEnumerable<SyntaxTree> trees) : this(trees, "")
    { }

    // the class of each name that carries a doc, which is read when it is asked for
    private static IEnumerable<IPair<string, Doc>> Classes(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations) =>
        declarations.Keys()
            .AsMapped(name =>
                (
                    Name: name,
                    Class: new NearestClassAnswer(declarations)
                        .Of(
                            SyntaxFactory.IdentifierName(name)
                        )
                )
            ).AsFiltered(named =>
                new SummaryWords(named.Class)
                    .Any()
            ).AsMapped(named => new AsPair<string, Doc>(named.Name, new DeclarationDoc(named.Class).Value));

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
                        method,
                        new AsText(() => $"{method.Identifier}{method.TypeParameterList}{new UnindentedCode(method.ParameterList).Str()}")
                    ).Value
                )
            );
}
