using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a reading whose Matching is handed the given fact, of a run that lets one post through.</summary>
public sealed class DrawnMatching(string fact, string source) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(async () =>
    {
        var chain = await new ReadChain(
            "Reading",
            $"{source} public sealed class Reading(Posts posts, Timeline timeline) : UseCaseEnvelope<Post>(posts.AsSeed().Matching({fact}));"
        ).Yield();
        return await new DrawnRun(
            "Reading",
            """[{"step":"Matching","deed":"Yielded","value":"Post"}]""",
            [.. chain.Rings]
        ).Yield();
    })
);
