using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A use case as the overview shows it: the entity it is about, which is the first folder under UseCases in its
/// place, and the part of the application above that folder; its doc, whether it writes, the steps of its chain, every
/// outcome it can yield with those the given ends of its runs reach, and how many runs there are.
/// </summary>
public sealed class UseCaseCard(string name, string place, string doc, Chain chain, IReadOnlyList<string> ends)
{
    /// <summary>The card as the overview page reads it.</summary>
    public JsonObject Card()
    {
        var folders = place.Length == 0 ? [] : place.Split('.');
        var at = Array.IndexOf(folders, "UseCases");
        var reached = ends.Select(Brief)
            .ToList();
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
                    )
                    .ToArray<JsonNode>()
            ),
            ["runs"] = ends.Count
        };
    }

    // a record as the name of its type, as the pages write it: NoSuchPost { PostId = 3d9b… } is NoSuchPost
    private static string Brief(string end) =>
        Regex.Replace(end, @"^(\w+) \{[\s\S]*\}$", "$1");
}
