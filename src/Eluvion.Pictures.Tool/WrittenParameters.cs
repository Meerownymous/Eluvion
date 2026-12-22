using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameters in the head of the class that the given parts declare, each as its name and what it is written to be.</summary>
public sealed class WrittenParameters(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<(string Name, TypeSyntax Written)>(
    new ClassParameters(parts)
        .SelectMany(parameter =>
            parameter.ChildNodes()
                .OfType<TypeSyntax>()
                .AsMapped(written => (parameter.Identifier.Text, written))
        )
);
