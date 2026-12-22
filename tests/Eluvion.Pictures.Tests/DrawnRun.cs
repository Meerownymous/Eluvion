using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a run on the given rings, of passages in JSON, the last of which tells what came out or escaped.</summary>
public sealed class DrawnRun(string useCase, string passages, params Ring[] rings) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
    {
        var passed = new DeserializedScalar<List<PicturedPassage>>(passages)
            .Value();
        return new RunDrawing(
            new Chain(rings, [], [], []),
            passed[^1].Deed == "Threw"
                ? new Picture("runs", passed, useCase, Escaped: passed[^1].Value)
                : new Picture("runs", passed, useCase, passed[^1].Value),
            new ClassDocMap([])
        ).Json()
            .AsObject();
    })
);
