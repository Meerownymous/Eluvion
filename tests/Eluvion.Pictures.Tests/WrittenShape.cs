using System.Text.Json.Nodes;
using Eluvion.Seed;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>Class with the given name from a list of shapes, and its interface, both written with the classes in their angle brackets.</summary>
public sealed class WrittenShape(string name, ISeed<JsonNode> shapes) : SeedEnvelope<IEnumerable<string>>(
    new AsSeed<IEnumerable<string>>(async () =>
        (
            await shapes.Yield()
        ).AsArray()
            .AsFiltered(shape => (string?)shape?[0] == name)
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .AsMapped(at => $"{shape?[at]}")
            )
    )
);
