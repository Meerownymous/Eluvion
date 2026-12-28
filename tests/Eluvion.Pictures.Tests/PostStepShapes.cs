using System.Text.Json.Nodes;
using Eluvion.Seed;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of what a posting makes by the given code, among an effect, a case of a blank post and its refusal.</summary>
public sealed class PostStepShapes(params string[] made) : SeedEnvelope<JsonNode>(
    new DrawnShapes(
        "Posting",
        $$"""
        /// <summary>An effect that adds the post it is given to the given repo.</summary>
        public sealed class InRepo(Store repo, Log log) : EffectEnvelope<Post>(_ => { });
        /// <summary>The post refused where it has no title.</summary>
        public sealed class BlankPost(Wish wish) : CraftEnvelope<Post, IOptional<Refusal>>(new ConditionalCraft<Post, Refusal>(_ => true, _ => new Refusal()));
        public sealed record Refusal();
        public sealed class Posting(Wish wish, Store repo, Log log) : UseCaseEnvelope<Post>(wish.AsSeed(){{new Joined("", made.AsMapped(step => $".Craft({step})")).Str()}});
        """
    )
);
