using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Drawing of a posting verified against a blank post, for a run with the given passages in JSON.</summary>
public sealed class DrawnPosting(string passages) : SeedEnvelope<JsonObject>(
    new DrawnRun(
        "Posting",
        passages,
        new Ring("wish", "seed", "await wish.AsSeed()"),
        new Ring("VerifiedAgainst", "craft", ".VerifiedAgainst(new BlankPost(wish))") { Step = "CraftSwitch" },
        new Ring("InRepo", "effect", ".Effect(new InRepo(repo))")
    )
);
