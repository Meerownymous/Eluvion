using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// One pictured run of a use case, as the pages draw it: the rings of the given chain, and the runs
/// the passages of the given picture make on them, told in words from the given docs.
/// </summary>
public sealed class DrawnCase(JsonObject chain, JsonObject picture, Docs docs)
{
    /// <summary>What every case says before its first run.</summary>
    public const string NOTHING = "Yield goes in, layer by layer. Nothing happens yet.";

    private sealed record Ev(int Ring, string Kind, string? V = null, string? X = null);

    /// <summary>The case: its title, its side, its rings, its runs and what came out.</summary>
    public JsonObject Case()
    {
        var rings = (JsonArray)chain["s"]!.DeepClone();
        var n = rings.Count;
        string Name(int i) => (string)rings[i]!["n"]!;
        string Doc(JsonNode? doc) => doc?["txt"] is { } txt ? (string)txt! : "";
        int Collector(int i) =>
            Enumerable.Range(
                i + 1,
                Math.Max(0, n - i - 1)
            )
                .Where(j => Name(j) == "Drained")
                .DefaultIfEmpty(i)
                .First();
        // .Matching(new PostedIn(…)), its argument on a line of its own where the source lays it out so
        string Fact(int i) => Regex.Replace((string)rings[i]!["c"]!, @"^.*?\(\s*new (\w+).*$", "$1", RegexOptions.Singleline);
        string FactDeed(string fact) =>
            new StepText(
                Doc(
                    docs.Of(fact)
                )
            )
                .Deed(fact);
        var result = picture["result"] is { } r ? (string?)r : null;

        var runs = new List<List<Ev>>();
        var revs = new List<Ev>();
        List<Ev>? cur = null;
        var prev = n + 1;
        foreach (var e in Passed(rings))
        {
            if (e.Kind == "rev") { revs.Add(e); continue; }
            if (cur is null || e.Ring <= prev) { cur = []; runs.Add(cur); }
            cur.Add(e);
            prev = e.Ring;
        }
        for (var k = 0; k < runs.Count; k++)
        {
            var evs = runs[k];
            // a value that came out of a ring and not out of the Matching above it stayed there
            var tail = evs[^1];
            if (k < runs.Count - 1 && tail.Kind == "out" && tail.Ring + 1 < n && Name(tail.Ring + 1) == "Matching")
                evs.Add(
                    new Ev(
                        tail.Ring + 1,
                        "stays",
                        tail.V,
                        Fact(tail.Ring + 1)
                    )
                );
            // a Spread the run passed without a value spawned none
            runs[k] = evs.SelectMany((a, at) =>
                new[] { a }
                    .Concat(
                        Enumerable.Range(
                            a.Ring + 1,
                            Math.Max(0, (at + 1 < evs.Count ? evs[at + 1].Ring : a.Ring) - a.Ring - 1)
                        )
                            .Where(j => Name(j) == "Spread")
                            .Select(j => new Ev(j, "end", X: "0"))
                    )
            )
                .ToList();
        }

        var outs = new JsonArray();
        for (var ui = 0; ui < runs.Count; ui++)
        {
            var evs = runs[ui];
            var (first, last, final) = (evs[0], evs[^1], ui == runs.Count - 1);
            var v = new JsonObject();
            var said = new JsonObject();
            var pulled = new JsonObject();
            var idle = new JsonObject();
            var from = ui == 0 ? n : (int)outs[^1]!["up"]!;
            var u = new JsonObject { ["from"] = from, ["to"] = first.Ring, ["v"] = v, ["out"] = said, ["in"] = pulled, ["idle"] = idle };
            // the rings above a Spread that spawned nothing, up to the next ring that acts, get no value
            for (var at = 0; at + 1 < evs.Count; at++)
                if (evs[at].Kind == "end")
                    for (var j = evs[at].Ring + 1; j < evs[at + 1].Ring; j++) idle[$"{j}"] = "does not run, for no value arrives";
            string? carried = null;
            foreach (var e in evs)
            {
                var (i, value, x) = (e.Ring, e.V, e.X);
                var ring = rings[i]!.AsObject();
                var kind = (string)ring["k"]!;
                var does = new StepText(
                    Doc(ring["doc"])
                )
                    .Deed(kind is "effect" ? "acts" : kind is "trigger" ? "fires" : "yields");
                if (e.Kind == "end") { v[$"{i}"] = 0; said[$"{i}"] = "spawns nothing"; continue; }
                if (e.Kind is "out" or "stays" && value != carried) v[$"{i}"] = value;
                if (e.Kind == "throw") { said[$"{i}"] = $"throws {x}"; value = carried; }
                else if (e.Kind == "fire") said[$"{i}"] = does;
                else if (e.Kind == "stays") said[$"{i}"] = $"{x} does not hold ({FactDeed(x!)}), {value} stays here";
                else if (Name(i) == "Matching") said[$"{i}"] = $"{Fact(i)} holds ({FactDeed(Fact(i))}), {value} travels on";
                else if (x == "pass") said[$"{i}"] = $"no refusal answers, {value} travels on";
                else if (Name(i) == "VerifiedAgainst") said[$"{i}"] = $"a refusal answers: {value}";
                else if (ring["br"] is JsonArray branches)
                {
                    ring["pick"] = int.Parse(x!);
                    said[$"{i}"] = $"{does}, and {branches[int.Parse(x!)]} runs";
                }
                else if (kind is "effect" or "trigger") said[$"{i}"] = does;
                else said[$"{i}"] = $"{does}: {value}";
                if (value is not null) carried = value;
            }
            int up;
            if (last.Kind == "throw") { up = last.Ring; u[revs.Count > 0 ? "hit" : "esc"] = 1; }
            else if (last.Kind == "stays") { up = last.Ring; u["stays"] = 1; }
            else if (final && result is not null) up = n;
            else { up = Collector(last.Ring); said[$"{up}"] = $"gathers {carried}"; }
            u["up"] = up;
            // the single value of a flow this run carries, where the run carries one
            var item = v.Where(entry =>
                Name(
                    int.Parse(entry.Key)
                ) == "Spread" && entry.Value is JsonValue value && value.ToString() != "0"
            )
                .OrderBy(entry => int.Parse(entry.Key))
                .Select(entry => entry.Value!.ToString())
                .FirstOrDefault(v[$"{first.Ring}"]?.ToString());
            if (ui == 0)
            {
                for (var j = 0; j < n; j++)
                    if (Name(j) == "Drained") pulled[$"{j}"] = "pulls one value after another";
            }
            else pulled[$"{from}"] = "pulls the next";
            var lead = ui == 0 ? "" : $"{Name(from)} pulls again. ";
            var say = u.ContainsKey("hit") || u.ContainsKey("esc")
                ? $"{carried} gets as far as {Name(up)}, which throws."
                : u.ContainsKey("stays")
                    ? $"{Name(up)} does not let {carried} through."
                    : idle.Count > 0
                        ? $"{Name(idle.Select(entry => int.Parse(entry.Key)).Min() - 1)} spawns no value, so {string.Join(", ", idle.Select(entry => Name(int.Parse(entry.Key))))} does not run. Out comes {result}."
                        : up == n && runs.Count == 1
                            ? $"Every ring does its part, and out comes {result}."
                            : up == n
                                ? $"{item ?? carried} runs through, and out comes {result}."
                                : $"{item ?? carried} runs as far as {Name(up)}.";
            var says = new JsonArray();
            if (ui == 0) says.Add(NOTHING);
            says.Add(lead + say);
            if (u.ContainsKey("esc")) says.Add("The exception goes out.");
            u["say"] = says;
            u["t"] = runs.Count > 1 && item is not null ? item : "asks";
            outs.Add(u);
        }
        if (revs.Count > 0)
        {
            var back = new JsonObject();
            foreach (var e in revs)
                back[$"{e.Ring}"] = $"{rings[e.Ring]!["back"]} {new StepText(Doc(rings[e.Ring]!["bdoc"])).Deed("takes it back")}";
            outs.Add(
                new JsonObject
                {
                    ["from"] = (int)outs[^1]!["up"]!, ["to"] = revs[^1].Ring, ["up"] = revs[^1].Ring, ["rev"] = 1, ["esc"] = 1,
                    ["t"] = "takes everything back",
                    ["say"] = new JsonArray("Everything goes back in reverse, to the start of the section.", "The exception goes out as it came."),
                    ["in"] = back, ["out"] = new JsonObject()
                }
            );
        }
        var drawn = new JsonObject
        {
            ["side"] = result is null ? "w" : "r", ["t"] = (string?)picture["title"], ["s"] = rings,
            ["end"] = result ?? (string?)picture["escaped"], ["runs"] = outs
        };
        if (result is null) drawn["bad"] = 1;
        if (chain["sec"] is { } sec) drawn["sec"] = sec.DeepClone();
        var heap = outs.Skip(1)
            .Where(run => run!["rev"] is null && Name((int)run["from"]!) == "Drained")
            .Select(run => (int?)run!["from"])
            .FirstOrDefault();
        if (heap is { } gathered) drawn["heap"] = gathered;
        return drawn;
    }

    // the passages of the picture, each placed on its ring; steps that are no ring of the chain are left out
    private List<Ev> Passed(JsonArray rings)
    {
        var names = rings.Select(ring => (string)(ring!["step"] ?? ring["n"])!)
            .ToList();
        var backs = new Dictionary<string, int>();
        var branches = new Dictionary<string, (int Ring, int At)>();
        for (var i = 0; i < rings.Count; i++)
        {
            if (rings[i]!["back"] is { } back) backs[(string)back!] = i;
            if (rings[i]!["br"] is JsonArray br)
                for (var j = 0; j < br.Count; j++) branches[(string)br[j]!] = (i, j);
        }
        var evs = new List<Ev>();
        var picked = new Dictionary<int, int>();
        var (seed, threw, last) = (false, false, 0);
        // a ring that holds the steps after it, entered and not yet passed: the value it took
        (int Ring, string? Value)? entered = null;
        foreach (var passage in picture["passages"]!.AsArray())
        {
            var (step, deed) = ((string)passage!["step"]!, (string)passage["deed"]!);
            var value = deed == "Fired" ? null : (string?)passage["value"];
            if (backs.TryGetValue(step, out var undone))
            {
                if (deed == "Acted") evs.Add(
                    new Ev(undone, "rev", value)
                );
                continue;
            }
            if (branches.TryGetValue(step, out var branch)) { picked[branch.Ring] = branch.At; continue; }
            var candidates = Enumerable.Range(0, names.Count)
                .Where(i => names[i] == step)
                .ToList();
            if (candidates.Count == 0) continue;
            // a ring that holds the steps after it yields last; the step that yielded before it was the run's way out
            if (candidates.All(i => i < last) && rings[candidates[0]]!["step"] is not null) continue;
            var r = candidates.Where(i => i >= last)
                .DefaultIfEmpty(candidates[0])
                .First();
            // a later ring runs, so no refusal answered: the value passed the holding ring
            if (entered is { } through && r > through.Ring)
            {
                evs.Add(
                    new Ev(through.Ring, "out", through.Value, "pass")
                );
                entered = null;
            }
            if (rings[r]!["step"] is not null && deed == "Took") entered = (r, value);
            if (rings[r]!["step"] is not null && deed == "Yielded") entered = null;
            last = r;
            // a seed that wears no envelope hands its value to the first step
            if (!seed && r > 0 && deed is "Took" or "Acted") evs.Add(
                new Ev(0, "out", value)
            );
            if (r == 0 || deed is "Took" or "Acted") seed = true;
            if (deed == "Took") continue;
            if (deed == "Threw")
            {
                if (!threw) evs.Add(
                    new Ev(r, "throw", X: value)
                );
                threw = true;
                continue;
            }
            evs.Add(
                new Ev(
                    r,
                    deed == "Fired" ? "fire" : "out",
                    value,
                    picked.TryGetValue(r, out var at) ? $"{at}" : null
                )
            );
        }
        return evs;
    }
}
