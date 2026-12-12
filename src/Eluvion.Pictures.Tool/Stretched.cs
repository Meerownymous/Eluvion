using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A picture as the picture of one run of a use case. A picture of a stretch of code knows only what the steps in it
/// did: its run is the run of the first of the given use cases that ends in it, or of the use case around it where
/// one makes it in its chain, and what that yielded or threw comes out. A picture that names its use case is taken as
/// it is.
/// </summary>
public sealed class Stretched(JsonObject picture, IReadOnlyDictionary<string, IReadOnlyCollection<string>> useCases)
{
    /// <summary>A picture of the runs of the given use cases, none of which makes another.</summary>
    public Stretched(JsonObject picture, IEnumerable<string> useCases)
        : this(
            picture,
            useCases.ToDictionary(useCase => useCase, IReadOnlyCollection<string> (_) => [])
        )
    { }

    /// <summary>The picture of the run; none where no use case ends in the stretch.</summary>
    public JsonObject? Picture()
    {
        if (picture.ContainsKey("useCase")) return picture;
        var passages = picture["passages"]?.AsArray() ?? [];
        bool Ends(JsonNode? passage, Func<string, bool> of) =>
            (string?)passage!["step"] is { } step && useCases.ContainsKey(step) && of(step) && (string?)passage["deed"] is "Yielded" or "Threw";
        var end = passages.ToList()
            .FindIndex(passage => Ends(passage, _ => true));
        if (end < 0) return null;
        // a use case made in the chain of another ends inside it: the run is the one of the use case around it
        for (var outer = end + 1; outer < passages.Count; outer++)
            if (Ends(passages[outer], step => useCases[step].Contains((string)passages[end]!["step"]!)))
                end = outer;
        var last = passages[end]!;
        var run = new JsonObject
        {
            ["title"] = picture["title"]?.DeepClone(),
            ["useCase"] = (string?)last["type"] ?? (string?)last["step"],
            ["passages"] = new JsonArray(
                passages.Take(end + 1)
                    .Select(passage => passage!.DeepClone())
                    .ToArray()
            )
        };
        // a step that threw is written as the name of what it threw and its message
        if ((string?)last["deed"] == "Threw") run["escaped"] = ((string?)last["value"] ?? "").Split(':')[0];
        else run["result"] = last["value"]?.DeepClone();
        return run;
    }
}
