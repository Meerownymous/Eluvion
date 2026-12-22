using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of a post creation that stores the post, with a way back, and publishes it.</summary>
public sealed class PostCreationChain() : SeedEnvelope<Chain>(
    new ReadChain("PostCreation", USE_CASE)
)
{
    private const string USE_CASE = """
        /// <summary>A post taken from the given body and stored.</summary>
        public sealed class PostCreation(string body, Store repo) : UseCaseEnvelope<Post>(
            new FromJson<Command>(body)
                .Craft(new AsPost())
                .Effect(new InRepo<Post>(repo), new OutOfRepo(repo))
                .Trigger(new Published(bus))
        );
        /// <summary>An effect that adds the post it is given to the given repo.</summary>
        public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });
        """;
}
