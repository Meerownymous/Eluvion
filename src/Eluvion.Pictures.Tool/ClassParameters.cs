using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameters in the head of the class or record that the given parts declare.</summary>
public sealed class ClassParameters(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<ParameterSyntax>(
    parts.SelectMany(part => part.ChildNodes())
        .OfType<ParameterListSyntax>()
        .SelectMany(list => list.Parameters)
);
