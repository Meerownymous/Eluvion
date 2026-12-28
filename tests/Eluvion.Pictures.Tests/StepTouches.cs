using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>What a step of the given sources, made by a tagging in a namespace, does with the wish and the branch of the tagging.</summary>
public sealed class StepTouches(string sources, string codeNamespace, string made) : SeedEnvelope<IEnumerable<Touch>>(
    new AsSeed<IEnumerable<Touch>>(async () =>
        (
            await new ReadChain(
                "PostTagging",
                $$"""
                {{sources}}
                namespace {{codeNamespace}}
                {
                    public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft({{made}}))
                    {
                        public sealed record Wish(Guid PostId);
                    }
                }
                """
            ).Yield()
        ).Rings[1]
            .Touches
    )
)
{
    private const string STEPS = """
        namespace App
        {
            public sealed class UnknownPost(IBranch branch, Guid postId) : CraftEnvelope<Tag, IOptional<NoSuchPost>>(new ConditionalCraft<Tag, NoSuchPost>(_ => branch.Recall().Entities<Post>().Has(postId), _ => new NoSuchPost(postId)));
            public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity => branch.Save(entity));
            public sealed class CommittedBranch<T>(IBranch branch) : CraftEnvelope<T, T>(new Committed(branch));
            public sealed class Committed(IBranch branch) : CraftEnvelope<object, object>(async value => { await branch.Commit(); return value; });
        }
        """;

    /// <summary>What the step that the given code makes does with the wish and the branch of a tagging, among four steps.</summary>
    public StepTouches(string made) : this(STEPS, "App", made)
    { }
}
