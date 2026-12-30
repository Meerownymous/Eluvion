using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Parts that a seed is built from: the parameters of its class or the value turned into a seed, with the fields of a record.</summary>
public sealed class SeedParts(
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
    ExpressionSyntax seed,
    IReadOnlyDictionary<string, TypeSyntax> parameters
) : EnumerableEnvelope<Part>(
    new MadeObjectAnswer()
        .Of(seed)
        .SelectMany(made =>
            new WrittenParameters(
                classes.Of(made)
            )
        ).Concat(
            ParametersMadeSeeds(seed, parameters)
        ).AsMapped(parameter =>
            new Part(
                parameter.Name,
                new MadeClassAnswer()
                    .Of(parameter.Written),
                RecordFields(classes, parameter.Written)
                    .ToList()
            )
        )
)
{
    private static IEnumerable<(string Name, TypeSyntax Written)> ParametersMadeSeeds(ExpressionSyntax expression, IReadOnlyDictionary<string, TypeSyntax> parameters) =>
        new SeededValues(expression)
            .OfType<IdentifierNameSyntax>()
            .AsMapped(made => made.Identifier.Text)
            .AsFiltered(parameters.ContainsKey)
            .AsMapped(name => (name, parameters[name]));

    private static IEnumerable<string> RecordFields(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, TypeSyntax written) =>
        new WrittenParameters(
            classes.Of(written)
                .OfType<RecordDeclarationSyntax>()
        ).AsMapped(field => $"{field.Written} {field.Name}");
}
