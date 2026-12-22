using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The name of a class behind its namespace and the classes around it: <c>App.PostTagging.Wish</c>.</summary>
public sealed class QualifiedClassName(TypeDeclarationSyntax declared) : TextEnvelope(
    new Joined(
        ".",
        new Split(new DeclaredNamespace(declared), @"\.")
            .Concat(
                declared.AncestorsAndSelf()
                    .OfType<TypeDeclarationSyntax>()
                    .AsReversed()
                    .AsMapped(each => each.Identifier.Text)
            )
    )
);
