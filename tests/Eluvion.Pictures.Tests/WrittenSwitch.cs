using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitch that the given code runs against its refusals, as its class and its interface, written with what each is of.</summary>
public sealed class WrittenSwitch(string sources, string[] code) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(() =>
    {
        SyntaxTree[] trees = [
            CSharpSyntaxTree.ParseText(sources)
        ];
        return new ShapesDrawing(
            trees,
            new SourceClassDocs(trees),
            [],
            code
        ).Json()
            .AsArray()
            .Where(shape => (string?)shape?[0] == "CraftSwitch")
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .Select(at => (string?)shape?[at])
            );
    })
);
