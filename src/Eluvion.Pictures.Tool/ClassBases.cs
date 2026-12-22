using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>What the class of the given parts is built on, in the order its sources list it: the envelope it wears, or its interfaces.</summary>
public sealed class ClassBases(IEnumerable<TypeDeclarationSyntax> parts) : EnumerableEnvelope<BaseTypeSyntax>(
    parts.SelectMany(part => part.ChildNodes())
        .OfType<BaseListSyntax>()
        .SelectMany(list => list.Types)
);
