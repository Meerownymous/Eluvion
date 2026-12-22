using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class RingTouchesTests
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
                await new StepTouches("wish.AsSeed()")
                    .Yield()
            ).Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void TakesTheClassNearestTheUseCaseWhereSeveralShareAName() =>
        Assert.Equal(
            ["branch reads"],
            new RingTouches(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                namespace App.Reading { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Recall()); }
                                namespace App.Posting { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Entity<Timeline>(id)); }
                                namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                                """
                            ]
                        )
                    ),
                    "App.Posting"
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownTimeline(branch, wish.TimelineId)")
                ],
                new Dictionary<string, string> { ["branch"] = "IBranch" }
            ).Select(touch => $"{touch.Parameter} {touch.How}")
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
            new RingTouches(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            "public sealed class OpenedBranch(IMemorizing memorizing) : SeedEnvelope<IBranch>(memorizing.NewBranch());"
                        ]
                    )
                ),
                [
                    SyntaxFactory.ParseExpression("new OpenedBranch(memorizing)")
                ],
                new Dictionary<string, string> { ["memorizing"] = "IMemorizing" }
            ).Select(touch => touch.Memory)
        );

    [Fact]
    public void TakesTheNearestClassWhateverItsNumberOfParameters() =>
        Assert.Equal(
            ["branch uses"],
            new RingTouches(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                                namespace App.Posting { public sealed class UnknownTimeline(IBranch branch) : SeedEnvelope<int>(branch.Recall()); }
                                """
                            ]
                        )
                    ),
                    "App.Posting"
                ),
                [
                    SyntaxFactory.ParseExpression("new UnknownTimeline(branch, wish.TimelineId)")
                ],
                new Dictionary<string, string> { ["branch"] = "IBranch" }
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void TakesInsideOfAStepTheClassNearerTheUseCaseOfTwoAsFarFromTheStep() =>
        Assert.Equal(
            ["branch commits"],
            new RingTouches(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                namespace Steps { public sealed class Kept(IBranch branch) : TriggerEnvelope(new Written(branch)); }
                                namespace App.Listing { public sealed class Written(IBranch branch) : TriggerEnvelope(() => branch.Save()); }
                                namespace App.Posting { public sealed class Written(IBranch branch) : TriggerEnvelope(() => branch.Commit()); }
                                """
                            ]
                        )
                    ),
                    "App.Posting"
                ),
                [
                    SyntaxFactory.ParseExpression("new Kept(branch)")
                ],
                new Dictionary<string, string> { ["branch"] = "IBranch" }
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );
}
