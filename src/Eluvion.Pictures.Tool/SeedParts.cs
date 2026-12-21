using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts a seed is built from: the parameters of its class or the value made a seed, with the fields of a record.</summary>
public sealed class SeedParts(
    ILookup<string, TypeDeclarationSyntax> declarations,
    ExpressionSyntax seed,
    string home,
    IReadOnlyDictionary<string, string> parameters
) : IReadOnlyList<Part>
{
    /// <summary>What the seed an expression makes is built from, where no parameter of the use case is made a seed.</summary>
    public SeedParts(ILookup<string, TypeDeclarationSyntax> declarations, ExpressionSyntax seed, string home)
        : this(declarations, seed, home, new Dictionary<string, string>())
    { }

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
            .Select(parameter => (Name: parameter.Identifier.Text, Type: $"{parameter.Type}"))
            .Concat(
                MadeSeeds(seed)
            ).Select(parameter =>
                new Part(
                    parameter.Name,
                    Bare(parameter.Type),
                    Fields(parameter.Type, home)
                        .ToList()
                )
            );

    // the parameter of the use case that the given expression makes a seed, as in wish.AsSeed(), with its type
    private IEnumerable<(string Name, string Type)> MadeSeeds(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<InvocationExpressionSyntax>()
            .Select(call => call.Expression)
            .OfType<MemberAccessExpressionSyntax>()
            .Where(access => access.Name.Identifier.Text == "AsSeed")
            .Select(access => access.Expression)
            .OfType<IdentifierNameSyntax>()
            .Select(made => made.Identifier.Text)
            .Where(parameters.ContainsKey)
            .Select(name => (name, parameters[name]));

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
