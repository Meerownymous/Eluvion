using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Every creation of an object with a list of arguments among the given nodes themselves, in their order.</summary>
public sealed class ObjectCreations(IEnumerable<SyntaxNode> nodes) : EnumerableEnvelope<ObjectCreation>(
    nodes.OfType<ObjectCreationExpressionSyntax>()
        .SelectMany(made =>
            made.ChildNodes()
                .OfType<ArgumentListSyntax>()
                .AsMapped(arguments => new ObjectCreation(made, arguments))
        )
);

/// <summary>A creation of an object, with the arguments it hands the constructor.</summary>
public sealed record ObjectCreation(ObjectCreationExpressionSyntax Expression, ArgumentListSyntax Arguments);
