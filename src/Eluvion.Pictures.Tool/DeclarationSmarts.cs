using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>What the pictures ask of the classes and records declared in the sources of an app.</summary>
public static class DeclarationSmarts
{
    /// <summary>The classes of a name that take a number of arguments, each with its parameters, the one nearest the given namespace first.</summary>
    public static IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> Nearest(
        this ILookup<string, TypeDeclarationSyntax> declarations,
        string name,
        int arguments,
        string home
    ) =>
        declarations[name]
            .OfType<ClassDeclarationSyntax>()
            .SelectMany(declared =>
                declared.ChildNodes()
                    .OfType<ParameterListSyntax>()
                    .Select(parameters => (Class: declared, Parameters: parameters))
            ).Where(declared => declared.Parameters.Parameters.Count == arguments)
            .OrderByDescending(declared =>
                declared.Class
                    .SharedParts(home)
            );

    /// <summary>How many leading parts the namespace of the declaration shares with the given namespace.</summary>
    public static int SharedParts(this SyntaxNode declared, string home) =>
        new NamespaceText(declared)
            .Text()
            .Split('.')
            .Zip(
                home.Split('.')
            ).TakeWhile(pair => pair.First == pair.Second)
            .Count();
}
