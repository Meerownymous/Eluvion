using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>One pictured run of a use case as the pages draw it: the rings of its chain, and the runs its passages make on them.</summary>
public sealed class RunDrawing(Chain chain, Picture picture) : IDrawing
{
    private sealed record PlacedPassage(int Ring, string Kind, string Value = "", string Note = "");

    public JsonNode Json()
    {
        var rings = chain.Rings;
        var n = rings.Count;
        string Name(int i) => rings[i].Name;
        int Collector(int i) =>
            Enumerable.Range(
                i + 1,
                Math.Max(0, n - i - 1)
            ).Where(j => Name(j) == "Drained")
                .DefaultIfEmpty(i)
                .First();
        var result = picture.Result;
        var picks = new Dictionary<int, int>();

        var runs = new List<List<PlacedPassage>>();
        var revs = new List<PlacedPassage>();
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
            var placed = runs[k];
            // a value that came out of a ring and not out of the Matching above it stayed there
            var tail = placed[^1];
            if (k < runs.Count - 1 && tail.Kind == "out" && tail.Ring + 1 < n && Name(tail.Ring + 1) == "Matching")
                placed.Add(
                    new PlacedPassage(tail.Ring + 1, "stays", tail.Value)
                );
            // a Spread the run passed without a value spawned none
            runs[k] = placed.SelectMany((a, at) =>
                new[] { a }
                    .Concat(
                        Enumerable.Range(
                            a.Ring + 1,
                            Math.Max(0, (at + 1 < placed.Count ? placed[at + 1].Ring : a.Ring) - a.Ring - 1)
                        ).Where(j => Name(j) == "Spread")
                            .Select(j => new PlacedPassage(j, "end", Note: "0"))
                    )
            ).ToList();
        }

        var outs = new JsonArray();
        // the ring each run starts from: the outside for the first, the ring the run before it went back up to after
        var froms = new List<int>();
        var up = n;
        for (var ui = 0; ui < runs.Count; ui++)
        {
            var placed = runs[ui];
            var (first, last, final) = (placed[0], placed[^1], ui == runs.Count - 1);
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
            for (var at = 0; at + 1 < placed.Count; at++)
                if (placed[at].Kind == "end")
                    for (var j = placed[at].Ring + 1; j < placed[at + 1].Ring; j++)
                    {
                        idle[$"{j}"] = "does not run, for no value arrives";
                        idling.Add(j);
                    }
            // the values the run carried, the one it carries now last
            var carried = new List<string>();
            foreach (var e in placed)
            {
                var (i, value, note) = (e.Ring, e.Value, e.Note);
                var ring = rings[i];
                var does = new StepDescription(ring.Doc.Txt, ring.Kind is "effect" ? "acts" : ring.Kind is "trigger" ? "fires" : "yields")
                    .Str();
                if (e.Kind == "end")
                {
                    v[$"{i}"] = 0;
                    held[i] = "0";
                    said[$"{i}"] = "spawns nothing";
                    continue;
                }
                if (e.Kind is "out" or "stays" && value != carried.LastOrDefault(""))
                {
                    v[$"{i}"] = value;
                    held.Remove(i);
                    if (value.Length > 0) held[i] = value;
                }
                if (e.Kind == "throw") { said[$"{i}"] = $"throws {note}"; value = carried.LastOrDefault(""); }
                else if (e.Kind == "fire") said[$"{i}"] = does;
                else if (e.Kind == "stays") said[$"{i}"] = $"{FactSentence(ring, "does not hold")}, {value} stays here";
                else if (Name(i) == "Matching") said[$"{i}"] = $"{FactSentence(ring, "holds")}, {value} travels on";
                else if (note.StartsWith("instead of ")) said[$"{i}"] = $"throws {note["instead of ".Length..]}, and {value} takes its place";
                else if (note == "pass") said[$"{i}"] = $"no refusal answers, {value} travels on";
                else if (Name(i) == "VerifiedAgainst") said[$"{i}"] = $"a refusal answers: {value}";
                else if (ring.Branches.Count > 0)
                {
                    picks[i] = int.Parse(note);
                    said[$"{i}"] = $"{does}, and {ring.Branches[int.Parse(note)]} runs";
                }
                else if (ring.Kind is "effect" or "trigger") said[$"{i}"] = does;
                else said[$"{i}"] = $"{does}: {value}";
                if (value.Length > 0) carried.Add(value);
            }
            if (last.Kind is "throw" or "stays") up = last.Ring;
            else if (final && result.Length > 0) up = n;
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
                ).Take(1)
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
            if (ui == 0)
                says.Add(
                    new InboundYield()
                        .Str()
                );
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
                back[$"{e.Ring}"] = $"{rings[e.Ring].Back} {new StepDescription(rings[e.Ring].BackDoc.Txt, "takes it back").Str()}";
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
            ["side"] = result.Length == 0 ? "w" : "r", ["t"] = picture.Title,
            ["s"] = new JsonArray(
                rings.Select((ring, i) =>
                    Picked(
                        ring,
                        picks.Where(pick => pick.Key == i)
                    )
                ).ToArray()
            ),
            ["end"] = new RunEnd(picture)
                .Str(),
            ["runs"] = outs
        };
        if (result.Length == 0) drawn["bad"] = 1;
        if (chain.Section.Count > 0)
            drawn["sec"] = new AsDrawing<IReadOnlyList<int>>(chain.Section)
                .Json();
        // a later run that a Drained pulls: the values it gathers heap up there
        foreach (var gathered in
            froms.Skip(1)
                .Where(at => Name(at) == "Drained")
                .Take(1)
        )
            drawn["heap"] = gathered;
        return drawn;
    }

    // what the fact of the given Matching answers, with what the fact is
    private static string FactSentence(Ring matching, string answer) =>
        $"{matching.Fact.Name} {answer} ({new StepDescription(matching.Fact.Txt, matching.Fact.Name).Str()})";

    // the ring as the page reads it, with the branch the run picked where it picked one
    private static JsonNode Picked(Ring ring, IEnumerable<KeyValuePair<int, int>> picks)
    {
        var drawn = new AsDrawing<Ring>(ring)
            .Json()
            .AsObject();
        foreach (var pick in picks) drawn["pick"] = pick.Value;
        return drawn;
    }

    // the passages of the picture, each placed on its ring; steps that are no ring of the chain are left out
    private List<PlacedPassage> Passed(IReadOnlyList<Ring> rings)
    {
        var backs = new Dictionary<string, int>();
        var branches = new Dictionary<string, (int Ring, int At)>();
        for (var i = 0; i < rings.Count; i++)
        {
            if (rings[i].Back.Length > 0) backs[rings[i].Back] = i;
            for (var j = 0; j < rings[i].Branches.Count; j++) branches[rings[i].Branches[j]] = (i, j);
        }
        var placed = new List<PlacedPassage>();
        var picked = new Dictionary<int, int>();
        var (seed, threw, last) = (false, false, 0);
        // the last passage in which the chain went on: a failure ahead of it was met inside the chain
        var lastPassed = picture.Passages
            .Select((passage, at) => (passage, at))
            .Where(each => Met(each.passage) || each.passage.Deed != "Threw" && !backs.ContainsKey(each.passage.Step) && rings.Any(ring => On(ring, each.passage.Step)))
            .Select(each => each.at)
            .LastOrDefault(-1);
        // the ring whose failure was met, with what it threw, until a value takes the place of its own
        var met = new List<(int Ring, string Thrown)>();
        // the ring that ran last, until the decorator its call puts around it is done too
        var ran = new List<Ring>();
        // a ring that holds the steps after it, entered and not yet passed: the value it took
        var entered = new List<(int Ring, string Value)>();
        foreach (var (passage, at) in picture.Passages.Select((passage, at) => (passage, at)))
        {
            var (step, deed) = (passage.Step, passage.Deed);
            var value = deed == "Fired" ? "" : passage.Value;
            if (backs.TryGetValue(step, out var undone))
            {
                if (deed == "Acted") placed.Add(new PlacedPassage(undone, "rev", value));
                continue;
            }
            if (branches.TryGetValue(step, out var branch)) { picked[branch.Ring] = branch.At; continue; }
            var candidates = Enumerable.Range(0, rings.Count)
                .Where(i => On(rings[i], step))
                .ToList();
            // a decorator that a call puts around its step may go by the name of a ring further on, and is none
            var around = deed == "Took"
                ? Next(rings, step, last)
                    .Any(ring => Decorator(ring) == step)
                : ran.Any(ring => Decorator(ring) == step);
            if (around || candidates.Count == 0)
            {
                // what escapes the decorator is what the last attempt or the fallback threw
                if (around && deed == "Threw" && placed.Count > 0 && placed[^1].Kind == "throw")
                    placed[^1] = placed[^1] with { Note = passage.Value };
                if (around && deed != "Took") ran = [];
                if (Met(passage))
                {
                    placed.AddRange(
                        met.Select(failure => new PlacedPassage(failure.Ring, "out", value, $"instead of {failure.Thrown}"))
                    );
                    met = [];
                }
                continue;
            }
            // a ring that holds the steps after it yields last; the step that yielded before it was the run's way out
            if (candidates.All(i => i < last) && rings[candidates[0]].Step.Length > 0) continue;
            var r = candidates.Where(i => i >= last)
                .DefaultIfEmpty(candidates[0])
                .First();
            // a later ring runs, so no refusal answered: the value passed the holding ring
            foreach (var through in entered.Where(through => r > through.Ring))
                placed.Add(new PlacedPassage(through.Ring, "out", through.Value, "pass"));
            entered = entered.Where(through => r <= through.Ring)
                .ToList();
            if (rings[r].Step.Length > 0 && deed == "Took") entered = [(r, value)];
            if (rings[r].Step.Length > 0 && deed == "Yielded") entered = [];
            last = r;
            ran = [rings[r]];
            // a seed that wears no envelope hands its value to the first step
            if (!seed && r > 0 && deed is "Took" or "Acted") placed.Add(new PlacedPassage(0, "out", value));
            if (r == 0 || deed is "Took" or "Acted") seed = true;
            if (deed == "Took") continue;
            if (deed == "Threw" && (at < lastPassed || picture.Result.Length > 0))
            {
                met = [(r, passage.Value)];
                continue;
            }
            met = [];
            if (deed == "Threw")
            {
                if (!threw) placed.Add(new PlacedPassage(r, "throw", Note: passage.Value));
                threw = true;
                continue;
            }
            placed.Add(
                new PlacedPassage(
                    r,
                    deed == "Fired" ? "fire" : "out",
                    value,
                    picked.TryGetValue(r, out var branchAt) ? $"{branchAt}" : ""
                )
            );
        }
        return placed;
    }

    // the ring that the given step runs in next, by its own name or by that of the decorator around it
    private static IEnumerable<Ring> Next(IReadOnlyList<Ring> rings, string step, int last)
    {
        var named = Enumerable.Range(0, rings.Count)
            .Where(i => On(rings[i], step) || Decorator(rings[i]) == step)
            .ToList();
        return named.Where(i => i > last)
            .Concat(named)
            .Take(1)
            .Select(i => rings[i]);
    }

    // the decorator that the call of the ring puts around its step; an empty text where it puts none
    private static string Decorator(Ring ring) =>
        ring.Code.Split('(')[0] switch
        {
            ".CraftOrRetry" or ".EffectOrRetry" => "Retrying",
            ".CraftOrFallback" => "BackFalling",
            ".CraftOrElse" => "FailureAsCase",
            _ => ""
        };

    // whether a decorator yielded, in place of the value of the step it holds where that one failed
    private static bool Met(PicturedPassage passage) =>
        passage is { Step: "BackFalling" or "FailureAsCase", Deed: "Yielded" };

    // whether the ring stands for the step of that name; a ring that holds the steps after it is passed as the step it runs in
    private static bool On(Ring ring, string step) =>
        ring.Step == step || ring.Step.Length == 0 && ring.Name == step;
}
