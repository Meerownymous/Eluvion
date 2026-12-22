using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The class nearest to the given namespace that a creation means by name and number of arguments, with its parameters, where a source declares one.</summary>
public sealed class NearestClass(ILookup<string, TypeDeclarationSyntax> declarations, ObjectCreationExpressionSyntax made, string home)
    : EnumerableEnvelope<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)>(() =>
        new NearestDeclarations<ClassDeclarationSyntax>(
            declarations[
                new MadeClassAnswer()
                    .Of(made)
            ].OfType<ClassDeclarationSyntax>(),
            home
        ).SelectMany(declared =>
            declared.ChildNodes()
                .OfType<ParameterListSyntax>()
                .Select(parameters => (Class: declared, Parameters: parameters))
        ).Where(declared => declared.Parameters.Parameters.Count == Arguments(made))
            .Take(1)
    )
{
    private static int Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .Sum(arguments => arguments.Arguments.Count);
}
