using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Every creation of a class with a list of arguments among the given nodes themselves, in their order.</summary>
public sealed class ClassCreations(IEnumerable<SyntaxNode> nodes) : EnumerableEnvelope<ClassCreation>(
    nodes.OfType<ObjectCreationExpressionSyntax>()
        .SelectMany(made =>
            made.ChildNodes()
                .OfType<ArgumentListSyntax>()
                .AsMapped(arguments => new ClassCreation(made, arguments))
        )
);

/// <summary>A creation of a class, with the arguments it hands that class.</summary>
public sealed record ClassCreation(ObjectCreationExpressionSyntax Made, ArgumentListSyntax Arguments);
