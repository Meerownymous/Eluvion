using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class OutsideTests
{
    private const string STEPS = """
        public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<Tag, NoSuchPost>(new AsCase<Tag, NoSuchPost>(_ => branch.Recall().Entities<Post>().Has(postId), _ => new NoSuchPost(postId)));
        public sealed class InBranch<T>(IBranch branch) : EffectEnvelope<T>(entity => branch.Save(entity));
        public sealed class CommittedBranch<T>(IBranch branch) : CraftEnvelope<T, T>(new Committed(branch));
        public sealed class Committed(IBranch branch) : CraftEnvelope<object, object>(async value => { await branch.Commit(); return value; });
        """;

    private static readonly Dictionary<string, string> USE_CASE = new() { ["wish"] = "PostTagging.Wish", ["branch"] = "IBranch" };

    [Fact]
    public void ReadsWhereAStepRecallsTheBranch() =>
        Assert.Equal(
            ["branch reads", "wish takes"],
            Touches("new UnknownPost(branch, wish.PostId)")
        );

    [Fact]
    public void StagesWhereAStepSavesIntoTheBranch() =>
        Assert.Equal(
            ["branch stages"],
            Touches("new InBranch<Tag>(branch)")
        );

    [Fact]
    public void CommitsWhereAStepHandsTheBranchOnToACommit() =>
        Assert.Equal(
            ["branch commits"],
            Touches("new CommittedBranch<Tag>(branch)")
        );

    [Fact]
    public void TakesTheWishOfTheOneWhoCalls() =>
        Assert.Equal(
            ["wish takes"],
            Touches("new WishedTag(wish)")
        );

    [Fact]
    public void TakesTheClassNearestTheUseCaseWhereSeveralShareAName() =>
        Assert.Equal(
            ["branch reads"],
            new Outside(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace App.Reading { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Recall()); }
                        namespace App.Posting { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Entity<Timeline>(id)); }
                        namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                        """
                    )
                ]
            )
                .Of(
                    [
                        SyntaxFactory.ParseExpression("new UnknownTimeline(branch, wish.TimelineId)")
                    ],
                    new Dictionary<string, string> { ["branch"] = "IBranch" },
                    "App.Posting"
                )
                .Select(touch => $"{touch!["p"]} {touch["how"]}")
        );

    [Fact]
    public void BuildsTheSeedFromTheFieldsOfItsWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            new Outside(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace App;
                        public sealed class WishedTag(PostTagging.Wish wish) : SeedEnvelope<Tag>(new Tag(wish.PostId, wish.Label));
                        public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : SeedEnvelope<Tag>(new WishedTag(wish))
                        {
                            public sealed record Wish(Guid PostId, string Label);
                        }
                        public sealed record Wish(int Other);
                        """
                    )
                ]
            )
                .Built(
                    SyntaxFactory.ParseExpression("new WishedTag(wish)"),
                    "App"
                )
                .Select(part => $"{part!["p"]}: {part["t"]} {{ {string.Join(", ", part["f"]!.AsArray().Select(field => (string?)field))} }}")
                .Single()
        );

    [Fact]
    public void ReadsWhatEveryConditionAnswersWithAndWhy() =>
        Assert.Equal(
            ["UnknownPost: NoSuchPost, where no post is kept under the id", "BlankLabel: Unacceptable, where the label is blank"],
            new Outside(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace App.Other;
                        /// <summary>Elsewhere</summary>
                        public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new Missing(postId));
                        namespace App.Tagging;
                        /// <summary>NoSuchPost, where no post is kept under the id</summary>
                        public sealed class UnknownPost(IBranch branch, Guid postId) : CaseEnvelope<OneOf<Tag, NoSuchPost>>(() => true, new NoSuchPost(postId));
                        /// <summary>Unacceptable, where the label is blank</summary>
                        public sealed class BlankLabel(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, new Unacceptable("blank"));
                        """
                    )
                ]
            )
                .Conditions(
                    [
                        SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                        SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                    ],
                    "App.Tagging"
                )
                .Select(condition => $"{condition!["n"]}: {condition["y"]}, {((string)condition["txt"]!).Split(", ", 2)[1]}")
        );

    [Fact]
    public void TellsTheMemoryFromAValue() =>
        Assert.Equal(
            [true, false],
            new Outside(
                [
                    CSharpSyntaxTree.ParseText(STEPS)
                ]
            )
                .Of(
                    [
                        SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)")
                    ],
                    USE_CASE
                )
                .Select(touch => (bool)touch!["mem"]!)
        );

    private static IEnumerable<string> Touches(string made) =>
        new Outside(
            [
                CSharpSyntaxTree.ParseText(STEPS)
            ]
        )
            .Of(
                [
                    SyntaxFactory.ParseExpression(made)
                ],
                USE_CASE
            )
            .Select(touch => $"{touch!["p"]} {touch["how"]}");
}
