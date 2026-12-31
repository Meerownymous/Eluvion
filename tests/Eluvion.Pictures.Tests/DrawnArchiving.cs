using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Drawing of a run that archives every post, with the doc of its effect and its passages in JSON.</summary>
public sealed class DrawnArchiving(string doc, string passages) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(async () =>
    {
        var chain = await new ReadChain(
            "Archiving",
            $"""
            {doc}
            public sealed class InArchive(Archive archive);
            public sealed class Archiving(Posts posts, Archive archive) : UseCaseEnvelope<IEnumerable<Post>>(posts.AsSeed().AllAttempted(new InArchive(archive)));
            """
        ).Yield();
        return await new DrawnRun("Archiving", passages, [.. chain.Rings])
            .Yield();
    })
)
{
    /// <summary>Drawing of a run that archives every post without a failure, with the given doc of the effect.</summary>
    public DrawnArchiving(string doc) : this(doc, """[{"step":"AllAttempted","deed":"Acted","value":"Posts"}]""")
    { }
}
