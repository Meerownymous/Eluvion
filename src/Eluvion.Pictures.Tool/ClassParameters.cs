using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameters in the head of the given class or record.</summary>
public sealed class ClassParameters(TypeDeclarationSyntax declared) : EnumerableEnvelope<ParameterSyntax>(
    declared.ChildNodes()
        .OfType<ParameterListSyntax>()
        .SelectMany(list => list.Parameters)
);
