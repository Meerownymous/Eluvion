using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// One pictured run of a use case, as the pages draw it: the rings of the given chain, and the runs
/// the passages of the given picture make on them, told in words from the given docs.
/// </summary>
public sealed class DrawnCase(Chain chain, Picture picture, Docs docs)
{
    /// <summary>What every case says before its first run.</summary>
    public const string NOTHING = "Yield goes in, layer by layer. Nothing happens yet.";

    private sealed record Ev(int Ring, string Kind, string? V = null, string X = "");

    /// <summary>What came out of the run, or what escaped it; none where the picture tells neither.</summary>
    public IEnumerable<string> End() =>
        new[] { picture.Result, picture.Escaped }
            .OfType<string>()
            .Take(1);

    /// <summary>The case: its title, its side, its rings, its runs and what came out.</summary>
    public JsonObject Case()
    {
        var rings = chain.Rings;
        var n = rings.Count;
        string Name(int i) => rings[i].Name;
        int Collector(int i) =>
            Enumerable.Range(
                i + 1,
                Math.Max(0, n - i - 1)
            )
                .Where(j => Name(j) == "Drained")
                .DefaultIfEmpty(i)
                .First();
        // .Matching(new PostedIn(…)), its argument on a line of its own where the source lays it out so
        string Fact(int i) => Regex.Replace(rings[i].Code, @"^.*?\(\s*new (\w+).*$", "$1", RegexOptions.Singleline);
        string FactDeed(string fact) =>
            new StepText(
                docs.Text(fact)
            )
                .Deed(fact);
        var result = picture.Result;
        var picks = new Dictionary<int, int>();

        var runs = new List<List<Ev>>();
        var revs = new List<Ev>();
        var prev = n + 1;
        foreach (var e in Passed(rings))
        {
            if (e.Kind == "rev") { revs.Add(e); continue; }
            if (runs.Count == 0 || e.Ring <= prev) runs.Add([]);
            runs[^1].Add(e);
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
        // the ring each run starts from: the outside for the first, the ring the run before it went back up to after
        var froms = new List<int>();
        var up = n;
        for (var ui = 0; ui < runs.Count; ui++)
        {
            var evs = runs[ui];
            var (first, last, final) = (evs[0], evs[^1], ui == runs.Count - 1);
            var v = new JsonObject();
            // the values v writes, each at its ring
            var held = new Dictionary<int, string>();
            var said = new JsonObject();
            var pulled = new JsonObject();
            var idle = new JsonObject();
            var from = up;
            froms.Add(from);
            var u = new JsonObject { ["from"] = from, ["to"] = first.Ring, ["v"] = v, ["out"] = said, ["in"] = pulled, ["idle"] = idle };
            // the rings above a Spread that spawned nothing, up to the next ring that acts, get no value
            var idling = new List<int>();
            for (var at = 0; at + 1 < evs.Count; at++)
                if (evs[at].Kind == "end")
                    for (var j = evs[at].Ring + 1; j < evs[at + 1].Ring; j++)
                    {
                        idle[$"{j}"] = "does not run, for no value arrives";
                        idling.Add(j);
                    }
            // the values the run carried, the one it carries now last
            var carried = new List<string>();
            foreach (var e in evs)
            {
                var (i, value, x) = (e.Ring, e.V, e.X);
                var ring = rings[i];
                var does = new StepText(
                    Words(ring.Doc)
                )
                    .Deed(ring.Kind is "effect" ? "acts" : ring.Kind is "trigger" ? "fires" : "yields");
                if (e.Kind == "end")
                {
                    v[$"{i}"] = 0;
                    held[i] = "0";
                    said[$"{i}"] = "spawns nothing";
                    continue;
                }
                if (e.Kind is "out" or "stays" && value != carried.LastOrDefault())
                {
                    v[$"{i}"] = value;
                    held.Remove(i);
                    if (value is not null) held[i] = value;
                }
                if (e.Kind == "throw") { said[$"{i}"] = $"throws {x}"; value = carried.LastOrDefault(); }
                else if (e.Kind == "fire") said[$"{i}"] = does;
                else if (e.Kind == "stays") said[$"{i}"] = $"{x} does not hold ({FactDeed(x)}), {value} stays here";
                else if (Name(i) == "Matching") said[$"{i}"] = $"{Fact(i)} holds ({FactDeed(Fact(i))}), {value} travels on";
                else if (x == "pass") said[$"{i}"] = $"no refusal answers, {value} travels on";
                else if (Name(i) == "VerifiedAgainst") said[$"{i}"] = $"a refusal answers: {value}";
                else if (ring.Branches is { } branches)
                {
                    picks[i] = int.Parse(x);
                    said[$"{i}"] = $"{does}, and {branches[int.Parse(x)]} runs";
                }
                else if (ring.Kind is "effect" or "trigger") said[$"{i}"] = does;
                else said[$"{i}"] = $"{does}: {value}";
                if (value is not null) carried.Add(value);
            }
            if (last.Kind is "throw" or "stays") up = last.Ring;
            else if (final && result is not null) up = n;
            else
            {
                up = Collector(last.Ring);
                said[$"{up}"] = $"gathers {carried.LastOrDefault()}";
            }
            if (last.Kind == "throw") u[revs.Count > 0 ? "hit" : "esc"] = 1;
            if (last.Kind == "stays") u["stays"] = 1;
            u["up"] = up;
            // the single value of a flow this run carries, where the run carries one
            var item = held.Where(entry => Name(entry.Key) == "Spread" && entry.Value != "0")
                .OrderBy(entry => entry.Key)
                .Select(entry => entry.Value)
                .Concat(
                    held.Where(entry => entry.Key == first.Ring)
                        .Select(entry => entry.Value)
                )
                .Take(1)
                .ToList();
            if (ui == 0)
            {
                for (var j = 0; j < n; j++)
                    if (Name(j) == "Drained") pulled[$"{j}"] = "pulls one value after another";
            }
            else pulled[$"{from}"] = "pulls the next";
            var lead = ui == 0 ? "" : $"{Name(from)} pulls again. ";
            var say = last.Kind == "throw"
                ? $"{carried.LastOrDefault()} gets as far as {Name(up)}, which throws."
                : last.Kind == "stays"
                    ? $"{Name(up)} does not let {carried.LastOrDefault()} through."
                    : idling.Count > 0
                        ? $"{Name(idling.Min() - 1)} spawns no value, so {string.Join(", ", idling.Distinct().Select(Name))} does not run. Out comes {result}."
                        : up == n && runs.Count == 1
                            ? $"Every ring does its part, and out comes {result}."
                            : up == n
                                ? $"{item.Concat(carried.TakeLast(1)).FirstOrDefault()} runs through, and out comes {result}."
                                : $"{item.Concat(carried.TakeLast(1)).FirstOrDefault()} runs as far as {Name(up)}.";
            var says = new JsonArray();
            if (ui == 0) says.Add(NOTHING);
            says.Add(lead + say);
            if (last.Kind == "throw" && revs.Count == 0) says.Add("The exception goes out.");
            u["say"] = says;
            u["t"] = runs.Count > 1 && item.Count > 0 ? item[0] : "asks";
            outs.Add(u);
        }
        if (revs.Count > 0)
        {
            var back = new JsonObject();
            foreach (var e in revs)
                back[$"{e.Ring}"] = $"{rings[e.Ring].Back} {new StepText(Words(rings[e.Ring].BackDoc)).Deed("takes it back")}";
            outs.Add(
                new JsonObject
                {
                    ["from"] = up, ["to"] = revs[^1].Ring, ["up"] = revs[^1].Ring, ["rev"] = 1, ["esc"] = 1,
                    ["t"] = "takes everything back",
                    ["say"] = new JsonArray("Everything goes back in reverse, to the start of the section.", "The exception goes out as it came."),
                    ["in"] = back, ["out"] = new JsonObject()
                }
            );
        }
        var drawn = new JsonObject
        {
            ["side"] = result is null ? "w" : "r", ["t"] = picture.Title,
            ["s"] = new PageJson<IEnumerable<Ring>>(
                rings.Select((ring, i) => picks.TryGetValue(i, out var pick) ? ring with { Pick = pick } : ring)
            )
                .Node(),
            ["end"] = End()
                .FirstOrDefault(),
            ["runs"] = outs
        };
        if (result is null) drawn["bad"] = 1;
        if (chain.Section.Count > 0)
            drawn["sec"] = new PageJson<IReadOnlyList<int>>(chain.Section)
                .Node();
        // a later run that a Drained pulls: the values it gathers heap up there
        foreach (var gathered in
            froms.Skip(1)
                .Where(at => Name(at) == "Drained")
                .Take(1)
        )
            drawn["heap"] = gathered;
        return drawn;
    }

    // the words of the given doc, where there is one
    private static string Words(Doc? doc) =>
        new[] { doc }
            .OfType<Doc>()
            .Select(given => given.Txt)
            .FirstOrDefault("");

    // the passages of the picture, each placed on its ring; steps that are no ring of the chain are left out
    private List<Ev> Passed(IReadOnlyList<Ring> rings)
    {
        var backs = new Dictionary<string, int>();
        var branches = new Dictionary<string, (int Ring, int At)>();
        for (var i = 0; i < rings.Count; i++)
        {
            if (rings[i].Back is { } back) backs[back] = i;
            if (rings[i].Branches is { } branched)
                for (var j = 0; j < branched.Count; j++) branches[branched[j]] = (i, j);
        }
        var evs = new List<Ev>();
        var picked = new Dictionary<int, int>();
        var (seed, threw, last) = (false, false, 0);
        // a ring that holds the steps after it, entered and not yet passed: the value it took
        (int Ring, string? Value)? entered = null;
        foreach (var passage in picture.Passages)
        {
            var (step, deed) = (passage.Step, passage.Deed);
            var value = deed == "Fired" ? null : passage.Value;
            if (backs.TryGetValue(step, out var undone))
            {
                if (deed == "Acted") evs.Add(
                    new Ev(undone, "rev", value)
                );
                continue;
            }
            if (branches.TryGetValue(step, out var branch)) { picked[branch.Ring] = branch.At; continue; }
            // a ring that holds the steps after it is passed as the step it runs in
            var candidates = Enumerable.Range(0, rings.Count)
                .Where(i => rings[i].Step == step || rings[i].Step is null && rings[i].Name == step)
                .ToList();
            if (candidates.Count == 0) continue;
            // a ring that holds the steps after it yields last; the step that yielded before it was the run's way out
            if (candidates.All(i => i < last) && rings[candidates[0]].Step is not null) continue;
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
            if (rings[r].Step is not null && deed == "Took") entered = (r, value);
            if (rings[r].Step is not null && deed == "Yielded") entered = null;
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
                    new Ev(r, "throw", X: passage.Value)
                );
                threw = true;
                continue;
            }
            evs.Add(
                new Ev(
                    r,
                    deed == "Fired" ? "fire" : "out",
                    value,
                    picked.TryGetValue(r, out var at) ? $"{at}" : ""
                )
            );
        }
        return evs;
    }
}
