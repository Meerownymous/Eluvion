using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>What the seed an expression makes is built from: each parameter of its class, with the fields of a record, read from declarations.</summary>
public sealed class SeedParts(ILookup<string, TypeDeclarationSyntax> declarations, ExpressionSyntax seed, string home) : IReadOnlyList<Part>
{
    public Part this[int index] =>
        Read()
            .ElementAt(index);

    public int Count =>
        Read()
            .Count();

    public IEnumerator<Part> GetEnumerator() =>
        Read()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<Part> Read() =>
        Creations(seed)
            .SelectMany(creation =>
                Class(
                    new MadeClassAnswer()
                        .Of(creation.Made.Type),
                    creation.Arguments.Arguments.Count,
                    home
                )
            ).SelectMany(declared => declared.Parameters.Parameters)
            .Select(parameter =>
                new Part(
                    parameter.Identifier.Text,
                    Bare($"{parameter.Type}"),
                    Fields($"{parameter.Type}", home)
                        .ToList()
                )
            );

    // the fields of the record of the given type, as type and name, the one nested in the type's qualifier first
    private IEnumerable<string> Fields(string className, string home)
    {
        var parts = className.Split('<')[0]
            .Split('.');
        return declarations[parts[^1]]
            .OfType<RecordDeclarationSyntax>()
            .SelectMany(record =>
                record.ChildNodes()
                    .OfType<ParameterListSyntax>()
                    .Select(fields => (Record: record, Fields: fields))
            ).OrderByDescending(record =>
                parts.Length > 1
                && record.Record.Ancestors()
                    .Take(1)
                    .OfType<TypeDeclarationSyntax>()
                    .Any(outer => outer.Identifier.Text == parts[^2])
            ).ThenByDescending(record =>
                record.Record
                    .SharedParts(home)
            ).Take(1)
            .SelectMany(record => record.Fields.Parameters)
            .Select(field => $"{field.Type} {field.Identifier}");
    }

    // the class of the given name made with the given number of arguments, the one nearest the given namespace;
    // none where the sources hold no such class
    private IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> Class(string name, int arguments, string home) =>
        declarations.Nearest(name, arguments, home)
            .Take(1);

    // the given expression where it makes a class in place and hands it arguments, with those arguments
    private static IEnumerable<(ObjectCreationExpressionSyntax Made, ArgumentListSyntax Arguments)> Creations(SyntaxNode expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .SelectMany(made =>
                made.ChildNodes()
                    .OfType<ArgumentListSyntax>()
                    .Select(arguments => (made, arguments))
            );

    private static string Bare(string className) =>
        className.Split('<')[0]
            .Split('.')[^1];
}
