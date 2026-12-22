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
                await new ReadChain(
                    "Tagging",
                    "public sealed class Tagging(Wish wish) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()));"
                ).Yield()
            ).Rings[0]
                .Touches
                .Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task TakesTheClassThatTheUseCaseMeansWhereSeveralShareAName() =>
        Assert.Equal(
            ["branch reads"],
            (
                await new StepTouches(
                    """
                    namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                    namespace App.Posting { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Entity<Timeline>(id)); }
                    namespace App.Reading { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Commit()); }
                    """,
                    "App.Posting",
                    "new UnknownTimeline(branch, Guid.Empty)"
                ).Yield()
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
    public async Task TellsTheMemorizingOfTheMemoryAsTheMemory() =>
        Assert.Equal(
            [true],
            (
                await new ReadChain(
                    "Opening",
                    """
                    public sealed class OpenedBranch(IMemorizing memorizing) : SeedEnvelope<IBranch>(memorizing.NewBranch());
                    public sealed class Opening(IMemorizing memorizing) : UseCaseEnvelope<IBranch>(new OpenedBranch(memorizing).Trigger(new Logged()));
                    """
                ).Yield()
            ).Rings[0]
                .Touches
                .Select(touch => touch.Memory)
        );

    [Fact]
    public async Task TakesTheClassThatTheUseCaseMeansWhateverItsParameters() =>
        Assert.Equal(
            ["branch uses"],
            (
                await new StepTouches(
                    """
                    namespace App.Listing { public sealed class UnknownTimeline(IBranch branch, Guid id) : SeedEnvelope<int>(branch.Save(id)); }
                    namespace App.Posting { public sealed class UnknownTimeline(IBranch branch) : SeedEnvelope<int>(branch.Recall()) { public UnknownTimeline(IBranch branch, Guid id) : this(branch) { } } }
                    """,
                    "App.Posting",
                    "new UnknownTimeline(branch, Guid.Empty)"
                ).Yield()
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task TakesInsideOfAStepTheClassThatTheStepIsUsing() =>
        Assert.Equal(
            ["branch commits"],
            (
                await new StepTouches(
                    """
                    namespace Steps { using App.Posting; public sealed class Kept(IBranch branch) : TriggerEnvelope(new Written(branch)); }
                    namespace App.Listing { public sealed class Written(IBranch branch) : TriggerEnvelope(() => branch.Save()); }
                    namespace App.Posting { public sealed class Written(IBranch branch) : TriggerEnvelope(() => branch.Commit()); }
                    """,
                    "App.Posting",
                    "new Steps.Kept(branch)"
                ).Yield()
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task ReadsWhatEveryPartOfAStepDoes() =>
        Assert.Equal(
            ["branch commits"],
            (
                await new StepTouches(
                    """
                    namespace App
                    {
                        public sealed partial class Kept(IBranch branch) : TriggerEnvelope(() => branch.Save());
                        public sealed partial class Kept { private Task Written() => branch.Commit(); }
                    }
                    """,
                    "App",
                    "new Kept(branch)"
                ).Yield()
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );

    [Theory]
    [InlineData("new Kept(wish.PostId, branch: branch)", "wish takes", "branch commits")]
    [InlineData("new Kept(branch: branch, id: wish.PostId)", "branch commits", "wish takes")]
    public async Task ReadsWhatAStepDoesWithAnArgumentThatNamesItsParameter(string made, params string[] touches) =>
        Assert.Equal(
            touches,
            (
                await new StepTouches(
                    "namespace App { public sealed class Kept(Guid id, IRecall recall = default, IBranch branch = default) : TriggerEnvelope(() => { recall.Post(id); branch.Commit(); }); }",
                    "App",
                    made
                ).Yield()
            ).AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );
}
