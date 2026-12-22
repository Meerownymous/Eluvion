using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The classes that a creation can mean by name and number of arguments, each with its parameters, the nearest to the given namespace first.</summary>
public sealed class NearestClasses(ILookup<string, TypeDeclarationSyntax> declarations, ObjectCreationExpressionSyntax made, string home)
    : EnumerableEnvelope<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)>(() =>
        new NearestDeclarations<ClassDeclarationSyntax>(
            declarations[Named(made)]
                .OfType<ClassDeclarationSyntax>(),
            home
        ).SelectMany(declared =>
            declared.ChildNodes()
                .OfType<ParameterListSyntax>()
                .Select(parameters => (Class: declared, Parameters: parameters))
        ).Where(declared => declared.Parameters.Parameters.Count == Arguments(made))
    )
{
    private static string Named(ObjectCreationExpressionSyntax made) =>
        new MadeClassAnswer()
            .Of(made.Type);

    private static int Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .Sum(arguments => arguments.Arguments.Count);
}
