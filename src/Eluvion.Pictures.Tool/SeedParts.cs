using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts a seed is built from: the parameters of its class or the value made a seed, with the fields of a record.</summary>
public sealed class SeedParts(
    ILookup<string, TypeDeclarationSyntax> declarations,
    ExpressionSyntax seed,
    string home,
    IReadOnlyDictionary<string, string> parameters
) : EnumerableEnvelope<Part>(
    new[] { seed }
        .OfType<ObjectCreationExpressionSyntax>()
        .SelectMany(made => new NearestClass(declarations, made, home))
        .SelectMany(declared => declared.Parameters.Parameters)
        .Select(parameter => (Name: parameter.Identifier.Text, Type: $"{parameter.Type}"))
        .Concat(
            MadeSeeds(seed, parameters)
        ).Select(parameter =>
            new Part(
                parameter.Name,
                new BareClassText(parameter.Type)
                    .Str(),
                Fields(declarations, parameter.Type, home)
                    .ToList()
            )
        )
)
{
    /// <summary>What the seed an expression makes is built from, where no parameter of the use case is made a seed.</summary>
    public SeedParts(ILookup<string, TypeDeclarationSyntax> declarations, ExpressionSyntax seed, string home)
        : this(declarations, seed, home, new Dictionary<string, string>())
    { }

    // the parameter of the use case that the given expression makes a seed, as in wish.AsSeed(), with its type
    private static IEnumerable<(string Name, string Type)> MadeSeeds(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        new MemberCalls(expression)
            .Where(call => call.Name == "AsSeed")
            .Select(call => call.On)
            .OfType<IdentifierNameSyntax>()
            .Select(made => made.Identifier.Text)
            .Where(parameters.ContainsKey)
            .Select(name => (name, parameters[name]));

    // the fields of the record of the given type, as type and name, the one nested in the type's qualifier first
    private static IEnumerable<string> Fields(ILookup<string, TypeDeclarationSyntax> declarations, string className, string home) =>
        new NearestDeclarations<RecordDeclarationSyntax>(
            declarations[
                new BareClassText(className)
                    .Str()
            ].OfType<RecordDeclarationSyntax>(),
            home
        ).OrderByDescending(record =>
            Qualifiers(className)
                .Any(qualifier =>
                    record.Ancestors()
                        .Take(1)
                        .OfType<TypeDeclarationSyntax>()
                        .Any(outer => outer.Identifier.Text == qualifier)
                )
        ).SelectMany(record =>
            record.ChildNodes()
                .OfType<ParameterListSyntax>()
        ).Take(1)
            .SelectMany(fields => fields.Parameters)
            .Select(field => $"{field.Type} {field.Identifier}");

    // the class or the last part of the namespace that qualifies the given name of a class, where one does
    private static IEnumerable<string> Qualifiers(string className) =>
        new[] { SyntaxFactory.ParseTypeName(className) }
            .OfType<QualifiedNameSyntax>()
            .Select(name =>
                new MadeClassAnswer()
                    .Of(name.Left)
            );
}
