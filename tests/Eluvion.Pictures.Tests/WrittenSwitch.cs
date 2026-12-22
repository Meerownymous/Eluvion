using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The CraftSwitch that the given code runs against its refusals, as its class and its interface, written with what each is of.</summary>
public sealed class WrittenSwitch(string sources, string[] code) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(() =>
        new ShapesDrawing(
            new SourceDeclarationMap(
                new ParsedSources([sources])
            ),
            new ClassDocMap([]),
            [],
            code
        ).Json()
            .AsArray()
            .AsFiltered(shape => (string?)shape?[0] == "CraftSwitch")
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .AsMapped(at => (string?)shape?[at])
            )
    )
);
