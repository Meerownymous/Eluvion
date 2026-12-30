using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Parameters in the head of a class or record.</summary>
public sealed class ClassParameters(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<ParameterSyntax>(
    parts.SelectMany(part => part.ChildNodes())
        .OfType<ParameterListSyntax>()
        .SelectMany(list => list.Parameters)
);
