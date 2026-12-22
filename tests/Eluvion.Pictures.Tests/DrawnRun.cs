using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a run on the given rings, of passages in JSON, the last of which tells what came out or escaped.</summary>
public sealed class DrawnRun(string useCase, string passages, IMap<string, Doc> docs, params Ring[] rings) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
    {
        var passed = new Deserialized<List<PicturedPassage>>(passages)
            .Value();
        return new RunDrawing(
            new Chain(rings, [], [], []),
            passed[^1].Deed == "Threw"
                ? new Picture("runs", passed, useCase, Escaped: passed[^1].Value)
                : new Picture("runs", passed, useCase, passed[^1].Value),
            docs
        ).Json()
            .AsObject();
    })
)
{
    /// <summary>The case drawn of a run on the given rings, whose passages name no class that has a doc.</summary>
    public DrawnRun(string useCase, string passages, params Ring[] rings) : this(useCase, passages, new ClassDocs([]), rings)
    { }
}
