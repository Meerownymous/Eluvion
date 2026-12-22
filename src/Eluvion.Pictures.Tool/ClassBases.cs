using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>What the given class is built on, in the order its source lists it: the envelope it wears, or its interfaces.</summary>
public sealed class ClassBases(ClassDeclarationSyntax declared) : EnumerableEnvelope<BaseTypeSyntax>(
    declared.ChildNodes()
        .OfType<BaseListSyntax>()
        .SelectMany(list => list.Types)
);
