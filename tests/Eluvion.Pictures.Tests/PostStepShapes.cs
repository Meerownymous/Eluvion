using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the named classes among an effect on a post, a case of a blank post and its refusal.</summary>
public sealed class PostStepShapes(params string[] names) : SeedEnvelope<JsonArray>(
    new AsSeed<JsonArray>(() =>
    {
        SyntaxTree[] trees = [
            CSharpSyntaxTree.ParseText(SOURCES)
        ];
        return new ClassShapes(
            trees,
            new SourceClassDocs(trees)
        ).Of(names);
    })
)
{
    private const string SOURCES = """
        /// <summary>An effect that adds the post it is given to the given repo.</summary>
        public sealed class InRepo(Store repo, Log log) : EffectEnvelope<Post>(_ => { });
        /// <summary>The post refused where it has no title.</summary>
        public sealed class BlankPost(Wish wish) : CaseEnvelope<Post, Refusal>(new AsCase<Post, Refusal>(_ => true, _ => new Refusal()));
        public sealed record Refusal();
        """;
}
