using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Every creation of an object with an argument list among exactly these nodes, in order.</summary>
public sealed class ObjectCreations(IEnumerable<SyntaxNode> nodes) : EnumerableEnvelope<ObjectCreation>(
    nodes.OfType<ObjectCreationExpressionSyntax>()
        .SelectMany(made =>
            made.ChildNodes()
                .OfType<ArgumentListSyntax>()
                .AsMapped(arguments => new ObjectCreation(made, arguments))
        )
);

/// <summary>Creation of an object, with the arguments it passes to the constructor.</summary>
public sealed record ObjectCreation(ObjectCreationExpressionSyntax Expression, ArgumentListSyntax Arguments);
