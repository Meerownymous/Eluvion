using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a creation that stores a post, of a run through the passages given as JSON.</summary>
public sealed class DrawnCreation(string passages) : SeedEnvelope<JsonObject>(
    new DrawnRun(
        "Creation",
        passages,
        new Ring("post", "seed", "await post.AsSeed()"),
        new Ring("InRepo", "effect", ".Effect(new InRepo(repo))")
        {
            Doc = new Doc("InRepo(Store repo)", "An effect that adds the post it is given to the given repo.")
        }
    )
);
