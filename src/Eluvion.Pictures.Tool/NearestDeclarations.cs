using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given declarations by name, of one name those nearest to a namespace first, one around it ahead of one beside it.</summary>
public sealed class NearestDeclarations(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations, string codeNamespace)
    : MapEnvelope<string, IEnumerable<TypeDeclarationSyntax>>(
        new BackFalling<string, IEnumerable<TypeDeclarationSyntax>>(
            new AsMap<string, IEnumerable<TypeDeclarationSyntax>>(() =>
                declarations.Pairs()
                    .AsMapped(named =>
                        new AsPair<string, IEnumerable<TypeDeclarationSyntax>>(
                            named.Key(),
                            () => Nearest(named.Value(), codeNamespace)
                        )
                    )
            ),
            _ => []
        )
    )
{
    private static IEnumerable<TypeDeclarationSyntax> Nearest(IEnumerable<TypeDeclarationSyntax> declared, string codeNamespace) =>
        declared.GroupBy(each =>
            new DeclaredNamespace(each)
                .Str()
        ).OrderByDescending(together => Shared(together.Key, codeNamespace))
            .ThenByDescending(together => IsAround(together.Key, codeNamespace))
            // of the parts of one class the one with its doc
            .SelectMany(together =>
                together.OrderByDescending(each =>
                    new SummaryWords(each)
                        .Any()
                )
            );

    // whether the namespace is that of the code or one around it, as the space outside of every namespace is
    private static bool IsAround(string name, string codeNamespace) =>
        name.Length == 0 || $"{codeNamespace}.".StartsWith($"{name}.");

    // how many leading parts of the two namespaces are the same
    private static int Shared(string one, string other) =>
        Parts(one)
            .Zip(
                Parts(other)
            ).TakeWhile(pair => pair.First == pair.Second)
            .Count();

    private static IEnumerable<string> Parts(string name) =>
        new Split(name, @"\.");
}
