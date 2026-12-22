using System.Diagnostics;
using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures;
using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Map;
using Tonga.Text;

// eluvion-pictures --app <folder> --tests <project> --out <folder> [--passages <folder>] [--with <folder>,…]
// Runs the tests with a folder for their pictures, then draws every use case of the app that a test pictured.
var options = args.AsMapped((arg, at) => (arg, at))
    .AsFiltered(pair => pair.arg.StartsWith("--") && pair.at + 1 < args.Length)
    .ToDictionary(pair => pair.arg[2..], pair => args[pair.at + 1]);
return options.ContainsKey("app") && options.ContainsKey("out") && (options.ContainsKey("tests") || options.ContainsKey("passages"))
    ? await Drawn(options)
    : Usage();

// says how the tool is called, and fails
static int Usage()
{
    Console.Error.WriteLine("usage: eluvion-pictures --app <folder> --tests <test project> --out <folder> [--passages <folder>] [--with <folder>,…]");
    return 2;
}

// draws every use case of the app that a test pictured into the folder of the given options
static async Task<int> Drawn(Dictionary<string, string> options)
{
    var app = Path.GetFullPath(options["app"]);
    var output = Directory.CreateDirectory(options["out"]).FullName;
    // made where the options name no folder for the passages, and gone once they are drawn
    using var temporary = new TempDirectory();
    var passages = options.TryGetValue("passages", out var given)
        ? Path.GetFullPath(given)
        : temporary.Value()
            .FullName;

    if (!options.ContainsKey("passages"))
    {
        var test = new ProcessStartInfo(
            "dotnet",
            [
                "test",
                Path.GetFullPath(options["tests"])
            ]
        );
        test.Environment[
            new FolderVariable()
                .Str()
        ] = passages;
        using var run = new Arrived<Process>(() => Process.Start(test))
            .Value();
        await run.WaitForExitAsync();
        if (run.ExitCode != 0) Console.Error.WriteLine($"The tests failed (exit {run.ExitCode}); the pictures show the runs they made.");
    }

    var trees = new ParsedSources(app)
        .ToList();
    // folders whose steps the app's use cases make, such as shared steps: read for their classes, not for use cases
    var steps = options.TryGetValue("with", out var with)
        ? new Split(with, ",")
            .SelectMany(folder =>
                new ParsedSources(
                    Path.GetFullPath(folder)
                )
            ).ToList()
        : [];
    var eluvion = new SourceCompilation(
        "Eluvion",
        new ParsedSources(),
        new RuntimeLibraries()
    ).Value();
    // compiled once, so a name in the app means the class that C# takes it for
    var models = new SourceModels(
        new AppCompilation(trees, steps, eluvion)
            .Value()
    );
    var classes = new ClassPartsAnswer(models);
    var values = new SeedValueAnswer(models);
    var docs = new ClassDocs(eluvion.SyntaxTrees, classes);
    // every use case of the app, each read once, for each is drawn
    var useCases = new AsDictionary<string, Chain>(
        new UseCaseChains(trees, docs, classes)
    );
    // the tests, for every run to show the test it comes from
    var tests = new PicturingTests(
        options.TryGetValue("tests", out var testProject)
            ? new ParsedSources(
                Directory.Exists(testProject)
                    ? Path.GetFullPath(testProject)
                    : new Arrived<string>(() =>
                        Path.GetDirectoryName(
                            Path.GetFullPath(testProject)
                        )
                    ).Value()
            )
            : []
    );
    // a picture becomes the run of the use case it recorded, cut where the use case yielded or threw
    var pictures = Directory.Exists(passages)
        ? Directory.GetFiles(passages, "*.json")
            .OrderBy(File.GetLastWriteTimeUtc)
            .SelectMany(path =>
                new Stretched(
                    new Deserialized<Picture>(
                        File.ReadAllText(path)
                    ).Value(),
                    useCases.Keys
                )
            ).ToList()
        : [];
    var appName = Path.GetFileName(
        new TrimmedRight(app, [Path.DirectorySeparatorChar])
            .Str()
    );
    var drawn = new List<string>();
    // every drawn use case as the overview shows it
    var cards = new JsonArray();
    foreach (var (name, chain) in useCases.AsSortedBy(useCase => useCase.Key))
    {
        // the runs that went as planned first, each side in the order the tests ran
        var runs = pictures
            .AsFiltered(picture => Named(picture) == name)
            .OrderBy(picture => picture.Escaped.Length > 0)
            .DistinctBy(picture => picture.Title)
            .ToList();
        if (runs.Count == 0) continue;
        var cases = new JsonObject();
        foreach (var picture in runs)
        {
            var drawnCase = new RunDrawing(chain, picture)
                .Json()
                .AsObject();
            var titled = new TitledRun(name, picture.Title);
            if (
                tests.Keys()
                    .Contains(titled)
            )
            {
                var test = tests[titled];
                drawnCase["test"] = test.Source;
                drawnCase["lit"] = new JsonArray(test.Lines.From, test.Lines.To);
            }
            // every value the use case can yield, for the pages to show which the tests reach
            drawnCase["yields"] = new AsDrawing<IReadOnlyList<string>>(chain.Yields)
                .Json();
            cases[$"c{cases.Count}"] = drawnCase;
        }
        // the classes of the use case, as the shapes page draws them
        var uses = new ShapesDrawing(
            classes,
            values,
            eluvion,
            chain.Calls,
            docs
        ).Json()
            .AsArray();
        File.WriteAllText(
            Path.Combine(output, $"{name}.shapes.html"),
            new UseCasePage(
                "shapes",
                $"{name} in Shapes",
                $"The shapes are read from the sources of Eluvion, the rings from the sources of {appName}, the runs from its tests. Pure helper objects such as envelopes, morphs and adapters are left out.",
                cases,
                uses,
                name,
                chain.Summary
            ).Html()
        );
        File.WriteAllText(
            Path.Combine(output, $"{name}.depth.html"),
            new UseCasePage(
                "depth",
                $"{name} in Depth",
                $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
                cases,
                uses,
                name,
                chain.Summary
            ).Html()
        );
        File.WriteAllText(
            Path.Combine(output, $"{name}.flow.html"),
            new UseCasePage(
                "flow",
                $"{name} as a Flow",
                $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
                cases,
                uses,
                name,
                chain.Summary
            ).Html()
        );
        drawn.Add(name);
        cards.Add(
            new CardDrawing(
                name,
                Place(chain.Namespace, appName),
                chain.Summary,
                chain,
                runs
            ).Json()
        );
    }
    var unpictured = useCases.Keys.Except(drawn)
        .Order()
        .ToList();
    File.WriteAllText(
        Path.Combine(output, "index.html"),
        new OverviewPage(
            $"{appName} use cases",
            new JsonArray(
                new JsonObject
                {
                    ["app"] = appName,
                    ["href"] = "",
                    ["cards"] = cards,
                    ["unpictured"] = new JsonArray(
                        unpictured
                            .AsMapped(name => (JsonNode)name)
                            .ToArray()
                    )
                }
            )
        ).Html()
    );
    Console.WriteLine($"{drawn.Count} use cases drawn into {output}" + (unpictured.Count > 0 ? $"; no test pictures {new Joined(", ", unpictured).Str()}" : ""));
    return 0;
}

// the given namespace, the app's own name left off: its folders, by the convention C# keeps
static string Place(string codeNamespace, string app) =>
    new Joined(
        ".",
        new Split(codeNamespace, @"\.")
            .AsMapped((part, at) => (part, at))
            .AsFiltered(folder => folder.at > 0 || folder.part != app)
            .AsMapped(folder => folder.part)
    ).Str();

// the name of the class of the use case a picture shows
static string Named(Picture picture) =>
    new Split(picture.UseCase, "[.+]", false)
        .Last();
