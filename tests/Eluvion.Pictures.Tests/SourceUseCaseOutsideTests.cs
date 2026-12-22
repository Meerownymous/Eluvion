using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class SourceUseCaseOutsideTests
{
    [Fact]
    public async Task ReadsWhereAStepRecallsTheBranch() =>
        Assert.Equal(
            ["branch reads", "wish takes"],
            (
                await new StepTouches("new UnknownPost(branch, wish.PostId)")
                    .Yield()
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task StagesWhereAStepSavesIntoTheBranch() =>
        Assert.Equal(
            ["branch stages"],
            (
                await new StepTouches("new InBranch<Tag>(branch)")
                    .Yield()
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task CommitsWhereAStepHandsTheBranchOnToACommit() =>
        Assert.Equal(
            ["branch commits"],
            (
                await new StepTouches("new CommittedBranch<Tag>(branch)")
                    .Yield()
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task TakesTheWishOfTheOneWhoCalls() =>
        Assert.Equal(
            ["wish takes"],
            (
                await new StepTouches("new WishedTag(wish)")
                    .Yield()
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void TakesTheClassNearestTheUseCaseWhereSeveralShareAName() =>
        Assert.Equal(
            ["branch reads"],
            new SourceUseCaseOutside(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace App.Reading { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Recall()); }
                        namespace App.Posting { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Entity<Timeline>(id)); }
                        namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                        """
                    )
                ]
            ).Of(
                [
                    SyntaxFactory.ParseExpression("new UnknownTimeline(branch, wish.TimelineId)")
                ],
                new Dictionary<string, string> { ["branch"] = "IBranch" },
                "App.Posting"
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void BuildsTheSeedFromTheFieldsOfItsWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            new SourceUseCaseOutside(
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
            ).Built(
                SyntaxFactory.ParseExpression("new WishedTag(wish)"),
                "App"
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {string.Join(", ", part.Fields)} }}")
                .Single()
        );

    [Fact]
    public void ReadsWhatEveryConditionAnswersWithAndWhy() =>
        Assert.Equal(
            ["UnknownPost: NoSuchPost, where no post is kept under the id", "BlankLabel: Unacceptable, where the label is blank"],
            new SourceUseCaseOutside(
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
            ).Conditions(
                [
                    SyntaxFactory.ParseExpression("new UnknownPost(branch, wish.PostId)"),
                    SyntaxFactory.ParseExpression("new BlankLabel(wish)")
                ],
                "App.Tagging"
            ).Select(condition => $"{condition.Name}: {condition.Answer}, {$"{condition.Txt}".Split(", ", 2)[1]}")
        );

    [Fact]
    public async Task TellsTheMemoryFromAValue() =>
        Assert.Equal(
            [true, false],
            (
                await new StepTouches("new UnknownPost(branch, wish.PostId)")
                    .Yield()
            ).Select(touch => touch.Memory)
        );

    [Fact]
    public void TellsTheMemorizingOfTheMemoryAsTheMemory() =>
        Assert.Equal(
            [true],
            new SourceUseCaseOutside(
                [
                    CSharpSyntaxTree.ParseText(
                        "public sealed class OpenedBranch(IMemorizing memorizing) : SeedEnvelope<IBranch>(memorizing.NewBranch());"
                    )
                ]
            ).Of(
                [
                    SyntaxFactory.ParseExpression("new OpenedBranch(memorizing)")
                ],
                new Dictionary<string, string> { ["memorizing"] = "IMemorizing" }
            ).Select(touch => touch.Memory)
        );
}
