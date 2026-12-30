using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Parameters in the head of a class, each with its name and its class as written in the code.</summary>
public sealed class WrittenParameters(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<(string Name, TypeSyntax Written)>(
    new ClassParameters(parts)
        .SelectMany(parameter =>
            parameter.ChildNodes()
                .OfType<TypeSyntax>()
                .AsMapped(written => (parameter.Identifier.Text, written))
        )
);
