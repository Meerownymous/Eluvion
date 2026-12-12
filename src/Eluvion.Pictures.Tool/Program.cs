using System.Diagnostics;
using System.Net;
using System.Text.Json.Nodes;
using Eluvion.Pictures;
using Eluvion.Pictures.Tool;

// eluvion-pictures --app <folder> --tests <project> --out <folder> [--passages <folder>]
// Runs the tests with a folder for their pictures, then draws every use case of the app that a test pictured.
var options = args.Select((arg, at) => (arg, at))
    .Where(pair => pair.arg.StartsWith("--") && pair.at + 1 < args.Length)
    .ToDictionary(pair => pair.arg[2..], pair => args[pair.at + 1]);
if (!options.ContainsKey("app") || !options.ContainsKey("out") || !(options.ContainsKey("tests") || options.ContainsKey("passages")))
{
    Console.Error.WriteLine("usage: eluvion-pictures --app <folder> --tests <test project> --out <folder> [--passages <folder>]");
    return 2;
}
var app = Path.GetFullPath(options["app"]);
var output = Directory.CreateDirectory(options["out"]).FullName;
var passages = options.TryGetValue("passages", out var given)
    ? Path.GetFullPath(given)
    : Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "eluvion-pictures-" + Guid.NewGuid())).FullName;

if (!options.ContainsKey("passages"))
{
    var test = new ProcessStartInfo("dotnet", ["test", Path.GetFullPath(options["tests"])]);
    test.Environment[Pictured<object>.FOLDER_VARIABLE] = passages;
    using var run = Process.Start(test)!;
    await run.WaitForExitAsync();
    if (run.ExitCode != 0) Console.Error.WriteLine($"The tests failed (exit {run.ExitCode}); the pictures show the runs they made.");
}

var trees = new Sources(app).Trees().ToList();
var docs = new Docs(trees.Concat(new Sources().Trees()));
var useCases = new UseCaseChains(trees, docs).All();
var pictures = Directory.Exists(passages)
    ? Directory.GetFiles(passages, "*.json").OrderBy(File.GetLastWriteTimeUtc).Select(path => JsonNode.Parse(File.ReadAllText(path))!.AsObject()).ToList()
    : [];
var appName = Path.GetFileName(app.TrimEnd(Path.DirectorySeparatorChar));
var drawn = new List<string>();
foreach (var (name, chain) in useCases.OrderBy(useCase => useCase.Key))
{
    var cases = new JsonObject();
    // the runs that went as planned first, each side in the order the tests ran
    foreach (var picture in pictures
                 .Where(picture => ((string)picture["useCase"]!).Split('.', '+')[^1] == name)
                 .OrderBy(picture => picture.ContainsKey("escaped"))
                 .DistinctBy(picture => (string?)picture["title"]))
        cases[$"c{cases.Count}"] = new DrawnCase(chain, picture, docs).Case();
    if (cases.Count == 0) continue;
    File.WriteAllText(Path.Combine(output, $"{name}.shapes.html"), new Page(
        "shapes", $"{name} in Shapes",
        $"The shapes are read from the sources of Eluvion, the rings from the sources of {appName}, the runs from its tests. Pure helper objects such as envelopes, morphs and adapters are left out.",
        cases).Html());
    File.WriteAllText(Path.Combine(output, $"{name}.depth.html"), new Page(
        "depth", $"{name} in Depth",
        $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
        cases).Html());
    drawn.Add(name);
}
var unpictured = useCases.Keys.Except(drawn).Order().ToList();
File.WriteAllText(Path.Combine(output, "index.html"), Index(appName, drawn, unpictured));
Console.WriteLine($"{drawn.Count} use cases drawn into {output}" + (unpictured.Count > 0 ? $"; no test pictures {string.Join(", ", unpictured)}" : ""));
return 0;

static string Index(string app, List<string> drawn, List<string> unpictured) =>
    $"""
    <!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <title>{WebUtility.HtmlEncode(app)} use cases</title>
    <style>body{"{"}font:16px/1.5 system-ui,sans-serif;max-width:44rem;margin:3rem auto;padding:0 1rem;color:#1d1d2b{"}"}a{"{"}color:inherit{"}"}li{"{"}margin:.3rem 0{"}"}</style></head>
    <body><h1>{WebUtility.HtmlEncode(app)} use cases</h1><ul>
    {string.Concat(drawn.Select(name => $"<li><b>{name}</b>: <a href=\"{name}.shapes.html\">shapes</a> · <a href=\"{name}.depth.html\">depth</a></li>"))}
    </ul>{(unpictured.Count > 0 ? $"<p>No test pictures {string.Join(", ", unpictured)}.</p>" : "")}</body></html>
    """;
