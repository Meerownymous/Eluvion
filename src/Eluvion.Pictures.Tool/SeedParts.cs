using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts a seed is built from: the parameters of its class or the value made a seed, with the fields of a record.</summary>
public sealed class SeedParts(
    Compilation sources,
    ExpressionSyntax seed,
    IReadOnlyDictionary<string, TypeSyntax> parameters
) : EnumerableEnvelope<Part>(
    new[] { seed }
        .OfType<ObjectCreationExpressionSyntax>()
        .SelectMany(made =>
            new ClassParameters(
                new ClassPartsAnswer(sources)
                    .Of(made)
            )
        ).SelectMany(parameter =>
            parameter.ChildNodes()
                .OfType<TypeSyntax>()
                .AsMapped(written => (Name: parameter.Identifier.Text, Written: written))
        ).Concat(
            MadeSeeds(seed, parameters)
        ).AsMapped(parameter =>
            new Part(
                parameter.Name,
                new MadeClassAnswer()
                    .Of(parameter.Written),
                Fields(sources, parameter.Written)
                    .ToList()
            )
        )
)
{
    // the parameter of the use case that the given expression makes a seed, as in wish.AsSeed(), with its type
    private static IEnumerable<(string Name, TypeSyntax Written)> MadeSeeds(ExpressionSyntax expression, IReadOnlyDictionary<string, TypeSyntax> parameters) =>
        new MemberCalls([expression])
            .AsFiltered(call => call.Name == "AsSeed")
            .AsMapped(call => call.On)
            .OfType<IdentifierNameSyntax>()
            .AsMapped(made => made.Identifier.Text)
            .AsFiltered(parameters.ContainsKey)
            .AsMapped(name => (name, parameters[name]));

    // the fields of the record that the given name means, as type and name; none where it means no record
    private static IEnumerable<string> Fields(Compilation sources, TypeSyntax written) =>
        new ClassParameters(
            new ClassPartsAnswer(sources)
                .Of(written)
                .OfType<RecordDeclarationSyntax>()
        ).AsMapped(field => $"{field.Type} {field.Identifier}");
}
