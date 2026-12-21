using System.Diagnostics;
using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures;
using Eluvion.Pictures.Tool;

// eluvion-pictures --app <folder> --tests <project> --out <folder> [--passages <folder>] [--with <folder>,…]
// Runs the tests with a folder for their pictures, then draws every use case of the app that a test pictured.
var options = args.Select((arg, at) => (arg, at))
    .Where(pair => pair.arg.StartsWith("--") && pair.at + 1 < args.Length)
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
        test.Environment[
            new FolderVariableText()
                .Text()
        ] = passages;
        using var run = new ArrivedScalar<Process>(() => Process.Start(test))
            .Value();
        await run.WaitForExitAsync();
        if (run.ExitCode != 0) Console.Error.WriteLine($"The tests failed (exit {run.ExitCode}); the pictures show the runs they made.");
    }

    var trees = new ParsedSources(app)
        .ToList();
    // folders whose steps the app's use cases make, such as shared steps: read for their classes, not for use cases
    var steps = options.TryGetValue("with", out var with)
        ? with.Split(',')
            .SelectMany(folder =>
                new ParsedSources(
                    Path.GetFullPath(folder)
                )
            ).ToList()
        : [];
    var docs = new SourceClassDocs(
        trees.Concat(steps)
            .Concat(
                new ParsedSources()
            )
    );
    var shapes = new ClassShapes(
        trees.Concat(steps),
        docs
    );
    // every use case of the app, each read once, for each is drawn
    var useCases = new UseCaseChains(
        trees,
        docs,
        new SourceUseCaseOutside(
            trees.Concat(steps)
        )
    ).ToDictionary();
    // the tests, for every run to show the test it comes from
    var tests = new TestSources(
        options.TryGetValue("tests", out var testProject)
            ? new ParsedSources(
                Directory.Exists(testProject)
                    ? Path.GetFullPath(testProject)
                    : new ArrivedScalar<string>(() =>
                        Path.GetDirectoryName(
                            Path.GetFullPath(testProject)
                        )
                    ).Value()
            )
            : []
    );
    // a picture of a stretch of code becomes the picture of the use case that ran in it
    var pictures = Directory.Exists(passages)
        ? Directory.GetFiles(passages, "*.json")
            .OrderBy(File.GetLastWriteTimeUtc)
            .SelectMany(path =>
                new Stretched(
                    new DeserializedScalar<Picture>(
                        File.ReadAllText(path)
                    ).Value(),
                    useCases.ToDictionary(
                        useCase => useCase.Key,
                        IReadOnlyCollection<string> (useCase) => useCase.Value.Uses
                    )
                )
            ).ToList()
        : [];
    var appName = Path.GetFileName(
        app.TrimEnd(Path.DirectorySeparatorChar)
    );
    var drawn = new List<string>();
    var places = new Dictionary<string, string>();
    // every drawn use case as the overview shows it
    var cards = new JsonArray();
    foreach (var (name, chain) in useCases.OrderBy(useCase => useCase.Key))
    {
        // the runs that went as planned first, each side in the order the tests ran
        var runs = pictures
            .Where(picture => Named(picture) == name)
            .OrderBy(picture => picture.Escaped.Length > 0)
            .DistinctBy(picture => picture.Title)
            .ToList();
        if (runs.Count == 0) continue;
        var cases = new JsonObject();
        foreach (var picture in runs)
        {
            var drawnCase = new DrawnCase(chain, picture, docs)
                .Case();
            if (
                tests.TryGetValue(
                    new TitledRun(name, picture.Title),
                    out var test
                )
            )
            {
                drawnCase["test"] = test.Source;
                drawnCase["lit"] = new JsonArray(test.Lines.From, test.Lines.To);
            }
            // every value the use case can yield, for the pages to show which the tests reach
            drawnCase["yields"] = new PageJson<IReadOnlyList<string>>(chain.Yields)
                .Node();
            cases[$"c{cases.Count}"] = drawnCase;
        }
        places[name] = Place(
            pictures.First(picture => Named(picture) == name),
            appName
        );
        File.WriteAllText(
            Path.Combine(output, $"{name}.shapes.html"),
            new UseCasePage(
                "shapes",
                $"{name} in Shapes",
                $"The shapes are read from the sources of Eluvion, the rings from the sources of {appName}, the runs from its tests. Pure helper objects such as envelopes, morphs and adapters are left out.",
                cases,
                shapes.Of(
                    chain.Uses,
                    chain.Rings.Select(ring => ring.Code),
                    name
                ),
                name,
                docs.GetValueOrDefault(name, new Doc()).Txt
            ).Html()
        );
        File.WriteAllText(
            Path.Combine(output, $"{name}.depth.html"),
            new UseCasePage(
                "depth",
                $"{name} in Depth",
                $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
                cases,
                shapes.Of(
                    chain.Uses,
                    chain.Rings.Select(ring => ring.Code),
                    name
                ),
                name,
                docs.GetValueOrDefault(name, new Doc()).Txt
            ).Html()
        );
        File.WriteAllText(
            Path.Combine(output, $"{name}.flow.html"),
            new UseCasePage(
                "flow",
                $"{name} as a Flow",
                $"The rings are read from the sources of {appName}, the runs from its tests. Pure helper objects are left out.",
                cases,
                shapes.Of(
                    chain.Uses,
                    chain.Rings.Select(ring => ring.Code),
                    name
                ),
                name,
                docs.GetValueOrDefault(name, new Doc()).Txt
            ).Html()
        );
        drawn.Add(name);
        cards.Add(
            new UseCaseCard(
                name,
                places[name],
                docs.GetValueOrDefault(name, new Doc()).Txt,
                chain,
                runs.Select(picture =>
                    new DrawnCase(chain, picture, docs)
                        .End()
                        .FirstOrDefault("")
                ).ToList()
            ).Card()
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
                            .Select(name => (JsonNode)name)
                            .ToArray()
                    )
                }
            )
        ).Html()
    );
    Console.WriteLine($"{drawn.Count} use cases drawn into {output}" + (unpictured.Count > 0 ? $"; no test pictures {string.Join(", ", unpictured)}" : ""));
    return 0;
}

// the namespace a use case sits in, the app's own name left off: its folders, by the convention C# keeps
static string Place(Picture picture, string app)
{
    var parts = picture.UseCase.Split('+')[0]
        .Split('.')[..^1];
    return string.Join('.', parts.Length > 0 && parts[0] == app ? parts[1..] : parts);
}

// the name of the class of the use case a picture shows
static string Named(Picture picture) =>
    picture.UseCase.Split('.', '+')[^1];
