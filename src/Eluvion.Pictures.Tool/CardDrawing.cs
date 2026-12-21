using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eluvion.Pictures.Tool;

/// <summary>A use case as the overview draws it: its place, its doc, the steps of its chain, and the outcomes its runs reach.</summary>
public sealed class CardDrawing(string name, string place, string doc, Chain chain, IReadOnlyList<Picture> runs) : IDrawing
{
    public JsonNode Json()
    {
        var folders = place.Length == 0 ? [] : place.Split('.');
        var at = Array.IndexOf(folders, "UseCases");
        var reached = runs.Select(run =>
            Brief(
                new EndText(run)
                    .Text()
            )
        ).ToList();
        var plain = chain.Yields
            .Where(outcome => !Regex.IsMatch(outcome, @"[\[<]"))
            .ToList();
        // a run that ends in none of the plain outcomes ends in one that holds many: 2 Comments
        var many = reached.Any(end => !plain.Contains(end));
        return new JsonObject
        {
            ["n"] = name,
            ["ctx"] = at > 0 ? string.Join('.', folders[..at]) : "",
            ["ent"] = at >= 0
                ? (at + 1 < folders.Length ? folders[at + 1] : "")
                : folders.FirstOrDefault(""),
            ["doc"] = doc,
            ["writes"] = chain.Rings.Any(ring => ring.Kind == "effect"),
            ["rings"] = new JsonArray(
                chain.Rings
                    .Select(ring => new JsonObject { ["n"] = ring.Name, ["k"] = ring.Kind })
                    .ToArray<JsonNode>()
            ),
            ["outs"] = new JsonArray(
                chain.Yields
                    .Select(outcome =>
                        new JsonObject
                        {
                            ["y"] = outcome,
                            ["hit"] = reached.Contains(outcome) || chain.Yields.Count == 1 || many && !plain.Contains(outcome)
                        }
                    ).ToArray<JsonNode>()
            ),
            ["runs"] = runs.Count
        };
    }

    // a record as the name of its type, as the pages write it: NoSuchPost { PostId = 3d9b… } is NoSuchPost
    private static string Brief(string end) =>
        Regex.Replace(end, @"^(\w+) \{[\s\S]*\}$", "$1");
}
