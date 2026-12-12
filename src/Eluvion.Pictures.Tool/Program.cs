using System.Diagnostics;
using System.Net;
using System.Text.Json.Nodes;
using Eluvion.Pictures;
using Eluvion.Pictures.Tool;

// eluvion-pictures --app <folder> --tests <project> --out <folder> [--passages <folder>] [--with <folder>,…]
// Runs the tests with a folder for their pictures, then draws every use case of the app that a test pictured.
var options = args.Select((arg, at) => (arg, at))
    .Where(pair => pair.arg.StartsWith("--") && pair.at + 1 < args.Length)
    .ToDictionary(pair => pair.arg[2..], pair => args[pair.at + 1]);
if (!options.ContainsKey("app") || !options.ContainsKey("out") || !(options.ContainsKey("tests") || options.ContainsKey("passages")))
{
    Console.Error.WriteLine("usage: eluvion-pictures --app <folder> --tests <test project> --out <folder> [--passages <folder>] [--with <folder>,…]");
    return 2;
}
var app = Path.GetFullPath(options["app"]);
var output = Directory.CreateDirectory(options["out"]).FullName;
var passages = options.TryGetValue("passages", out var given)
    ? Path.GetFullPath(given)
    : Directory.CreateDirectory(
        Path.Combine(Path.GetTempPath(), "eluvion-pictures-" + Guid.NewGuid())
    ).FullName;

if (!options.ContainsKey("passages"))
{
    var test = new ProcessStartInfo(
        "dotnet",
        [
            "test",
            Path.GetFullPath(options["tests"])
        ]
    );
    test.Environment[Pictured<object>.FOLDER_VARIABLE] = passages;
    using var run = Process.Start(test)!;
    await run.WaitForExitAsync();
    if (run.ExitCode != 0) Console.Error.WriteLine($"The tests failed (exit {run.ExitCode}); the pictures show the runs they made.");
}

var trees = new Sources(app)
    .Trees()
    .ToList();
// folders whose steps the app's use cases make, such as shared steps: read for their classes, not for use cases
var steps = options.TryGetValue("with", out var with)
    ? with.Split(',')
        .SelectMany(folder =>
            new Sources(
                Path.GetFullPath(folder)
            )
                .Trees()
        )
        .ToList()
    : [];
var docs = new Docs(
    trees.Concat(steps)
        .Concat(
            new Sources()
                .Trees()
        )
);
var shapes = new ClassShapes(
    trees.Concat(steps),
    docs
);
var useCases = new UseCaseChains(
    trees,
    docs,
    new Outside(
        trees.Concat(steps)
    )
)
    .All();
// the tests, for every run to show the test it comes from
var tests = new TestSources(
    options.TryGetValue("tests", out var testProject)
        ? new Sources(
            Directory.Exists(testProject)
                ? Path.GetFullPath(testProject)
                : Path.GetDirectoryName(
                    Path.GetFullPath(testProject)
                )!
        )
            .Trees()
        : []
);
// a picture of a stretch of code becomes the picture of the use case that ran in it
var pictures = Directory.Exists(passages)
    ? Directory.GetFiles(passages, "*.json")
        .OrderBy(File.GetLastWriteTimeUtc)
        .Select(path =>
            new Stretched(
                JsonNode.Parse(
                    File.ReadAllText(path)
                )!
                    .AsObject(),
                useCases.ToDictionary(
                    useCase => useCase.Key,
                    IReadOnlyCollection<string> (useCase) =>
                        useCase.Value["uses"]!.AsArray()
                            .Select(use => (string)use!)
                            .ToList()
                )
            )
                .Picture()
        )
        .OfType<JsonObject>()
        .ToList()
    : [];
var appName = Path.GetFileName(
    app.TrimEnd(Path.DirectorySeparatorChar)
);
var drawn = new List<string>();
var places = new Dictionary<string, string>();
foreach (var (name, chain) in useCases.OrderBy(useCase => useCase.Key))
{
    var cases = new JsonObject();
    // the runs that went as planned first, each side in the order the tests ran
    foreach (var picture in
        pictures
            .Where(picture => ((string)picture["useCase"]!).Split('.', '+')[^1] == name)
            .OrderBy(picture => picture.ContainsKey("escaped"))
            .DistinctBy(picture => (string?)picture["title"])
    )
    {
        var drawnCase = new DrawnCase(chain, picture, docs)
            .Case();
        if (tests.Of(name, (string?)picture["title"] ?? "") is { } test) drawnCase["test"] = test;
        if (tests.Stretch(name, (string?)picture["title"] ?? "") is var (from, to)) drawnCase["lit"] = new JsonArray(from, to);
        cases[$"c{cases.Count}"] = drawnCase;
    }
    // every value the use case can yield, for the pages to show which the tests reach
    foreach (var (_, drawnCase) in cases)
        if (chain["yields"] is { } yields) drawnCase!["yields"] = yields.DeepClone();
    if (cases.Count == 0) continue;
    places[name] = Place(
        pictures.First(picture => ((string)picture["useCase"]!).Split('.', '+')[^1] == name),
        appName
    );
    File.WriteAllText(
        Path.Combine(output, $"{name}.shapes.html"),
        new Page(
            "shapes",
            $"{name} in Shapes",
            $"The shapes are read from the sources of Eluvion, the rings from the sources of {appName}, the runs from its tests. Pure helper objects such as envelopes, morphs and adapters are left out.",
            cases,
            shapes.Of(
                chain["uses"]!.AsArray()
                    .Select(use => (string)use!),
                chain["s"]!.AsArray()
                    .Select(ring => (string)ring!["c"]!),
                name
            ),
            name,
            (string?)docs.Of(name)["txt"] ?? ""
        )
            .Html()
    );
    File.WriteAllText(
        Path.Combine(output, $"{name}.depth.html"),
        new Page(
            "depth",
            $"{name} in Depth",
            $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
            cases,
            shapes.Of(
                chain["uses"]!.AsArray()
                    .Select(use => (string)use!),
                chain["s"]!.AsArray()
                    .Select(ring => (string)ring!["c"]!),
                name
            ),
            name,
            (string?)docs.Of(name)["txt"] ?? ""
        )
            .Html()
    );
    File.WriteAllText(
        Path.Combine(output, $"{name}.flow.html"),
        new Page(
            "flow",
            $"{name} as a Flow",
            $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
            cases,
            shapes.Of(
                chain["uses"]!.AsArray()
                    .Select(use => (string)use!),
                chain["s"]!.AsArray()
                    .Select(ring => (string)ring!["c"]!),
                name
            ),
            name,
            (string?)docs.Of(name)["txt"] ?? ""
        )
            .Html()
    );
    drawn.Add(name);
}
var unpictured = useCases.Keys.Except(drawn)
    .Order()
    .ToList();
File.WriteAllText(
    Path.Combine(output, "index.html"),
    Index(appName, drawn, places, unpictured)
);
Console.WriteLine($"{drawn.Count} use cases drawn into {output}" + (unpictured.Count > 0 ? $"; no test pictures {string.Join(", ", unpictured)}" : ""));
return 0;

// the namespace a use case sits in, the app's own name left off: its folders, by the convention C# keeps
static string Place(JsonObject picture, string app)
{
    var parts = ((string)picture["useCase"]!).Split('+')[0].Split('.')[..^1];
    return string.Join('.', parts.Length > 0 && parts[0] == app ? parts[1..] : parts);
}

static string Index(string app, List<string> drawn, Dictionary<string, string> places, List<string> unpictured) =>
    $"""
    <!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <title>{WebUtility.HtmlEncode(app)} use cases</title>
    <style>body{"{"}font:16px/1.5 system-ui,sans-serif;max-width:48rem;margin:3rem auto;padding:0 1rem;color:#1d1d2b{"}"}a{"{"}color:inherit{"}"}ul{"{"}list-style:none;padding-left:1.25rem;margin:.2rem 0{"}"}body>ul{"{"}padding-left:0{"}"}li{"{"}margin:.25rem 0{"}"}.folder{"{"}color:#6b6b7b{"}"}.case b{"{"}margin-right:.5rem{"}"}</style></head>
    <body><h1>{WebUtility.HtmlEncode(app)} use cases</h1>
    {Tree(drawn.Select(name => (Folders: places[name].Length == 0 ? [] : places[name].Split('.'), Name: name)).ToList(), 0)}
    {(unpictured.Count > 0 ? $"<p>No test pictures {string.Join(", ", unpictured)}.</p>" : "")}</body></html>
    """;

// the use cases as nested lists, one level for every folder they share
static string Tree(List<(string[] Folders, string Name)> cases, int depth) =>
    "<ul>"
    + string.Concat(
        cases.Where(useCase => useCase.Folders.Length == depth)
            .OrderBy(useCase => useCase.Name)
            .Select(useCase =>
                $"<li class=\"case\"><b>{useCase.Name}</b><a href=\"{useCase.Name}.shapes.html\">shapes</a> · <a href=\"{useCase.Name}.depth.html\">table</a> · <a href=\"{useCase.Name}.flow.html\">flow</a></li>"
            )
    )
    + string.Concat(
        cases.Where(useCase => useCase.Folders.Length > depth)
            .GroupBy(useCase => useCase.Folders[depth])
            .OrderBy(folder => folder.Key)
            .Select(folder => $"<li><span class=\"folder\">{WebUtility.HtmlEncode(folder.Key)}/</span>{Tree(folder.ToList(), depth + 1)}</li>")
    )
    + "</ul>";
