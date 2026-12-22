using System.Text.Json.Nodes;
using Eluvion.Seed;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The class of the given name among some shapes, and its interface, each written with what it is of.</summary>
public sealed class WrittenShape(string name, ISeed<JsonNode> shapes) : SeedEnvelope<IEnumerable<string?>>(
    new AsSeed<IEnumerable<string?>>(async () =>
        (
            await shapes.Yield()
        ).AsArray()
            .AsFiltered(shape => (string?)shape?[0] == name)
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .AsMapped(at => (string?)shape?[at])
            )
    )
);
