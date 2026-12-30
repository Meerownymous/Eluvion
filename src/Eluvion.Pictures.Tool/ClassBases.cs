using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Bases of a class in the order its sources list them, such as its envelope or its interfaces.</summary>
public sealed class ClassBases(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<BaseTypeSyntax>(
    parts.SelectMany(part => part.ChildNodes())
        .OfType<BaseListSyntax>()
        .SelectMany(list => list.Types)
);
