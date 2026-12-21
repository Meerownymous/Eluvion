using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>What the step that the given code makes does with the wish and the branch of a tagging, among four steps.</summary>
public sealed class StepTouches(string made) : SeedEnvelope<IReadOnlyList<Touch>>(
    new AsSeed<IReadOnlyList<Touch>>(() =>
        new RingTouches(
            new SourceDeclarations(
                [
                    CSharpSyntaxTree.ParseText(STEPS)
                ]
            ),
            [
                SyntaxFactory.ParseExpression(made)
            ],
            new Dictionary<string, string> { ["wish"] = "PostTagging.Wish", ["branch"] = "IBranch" }
        )
    )
)
{
    private const string STEPS = """
        public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<Tag, NoSuchPost>(new AsCase<Tag, NoSuchPost>(_ => branch.Recall().Entities<Post>().Has(postId), _ => new NoSuchPost(postId)));
        public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity => branch.Save(entity));
        public sealed class CommittedBranch<T>(IBranch branch) : CraftEnvelope<T, T>(new Committed(branch));
        public sealed class Committed(IBranch branch) : CraftEnvelope<object, object>(async value => { await branch.Commit(); return value; });
        """;
}
