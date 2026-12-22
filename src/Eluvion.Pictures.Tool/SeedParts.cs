using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts a seed is built from: the parameters of its class or the value made a seed, with the fields of a record.</summary>
public sealed class SeedParts(
    IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
    ExpressionSyntax seed,
    IReadOnlyDictionary<string, string> parameters
) : EnumerableEnvelope<Part>(
    new[] { seed }
        .OfType<ObjectCreationExpressionSyntax>()
        .AsMapped(new NearestClassAnswer(declarations).Of)
        .SelectMany(declared => new ClassParameters(declared))
        .AsMapped(parameter => (Name: parameter.Identifier.Text, Type: $"{parameter.Type}"))
        .Concat(
            MadeSeeds(seed, parameters)
        ).AsMapped(parameter =>
            new Part(
                parameter.Name,
                new BareClassText(parameter.Type)
                    .Str(),
                Fields(declarations, parameter.Type)
                    .ToList()
            )
        )
)
{
    /// <summary>What the seed an expression makes is built from, where no parameter of the use case is made a seed.</summary>
    public SeedParts(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations, ExpressionSyntax seed)
        : this(declarations, seed, new Dictionary<string, string>())
    { }

    // the parameter of the use case that the given expression makes a seed, as in wish.AsSeed(), with its type
    private static IEnumerable<(string Name, string Type)> MadeSeeds(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        new MemberCalls([expression])
            .AsFiltered(call => call.Name == "AsSeed")
            .AsMapped(call => call.On)
            .OfType<IdentifierNameSyntax>()
            .AsMapped(made => made.Identifier.Text)
            .AsFiltered(parameters.ContainsKey)
            .AsMapped(name => (name, parameters[name]));

    // the fields of the record of the given type, as type and name, the one nested in the type's qualifier first
    private static IEnumerable<string> Fields(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations, string className) =>
        declarations[
            new BareClassText(className)
                .Str()
        ].OfType<RecordDeclarationSyntax>()
            .OrderByDescending(record =>
                Qualifiers(className)
                    .Any(qualifier =>
                        record.Ancestors()
                            .Take(1)
                            .OfType<TypeDeclarationSyntax>()
                            .Any(outer => outer.Identifier.Text == qualifier)
                    )
            ).Take(1)
            .SelectMany(record => new ClassParameters(record))
            .AsMapped(field => $"{field.Type} {field.Identifier}");

    // the class or the last part of the namespace that qualifies the given name of a class, where one does
    private static IEnumerable<string> Qualifiers(string className) =>
        new[] { SyntaxFactory.ParseTypeName(className) }
            .OfType<QualifiedNameSyntax>()
            .AsMapped(name =>
                new MadeClassAnswer()
                    .Of(name.Left)
            );
}
