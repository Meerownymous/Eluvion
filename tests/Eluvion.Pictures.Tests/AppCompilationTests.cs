using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class AppCompilationTests
{
    [Fact]
    public void LeavesTheUsingsOfTheStepsOutOfTheApp() =>
        Assert.Equal(
            new Doc(),
            new UseCaseChains(
                new AppCompilation(
                    new ParsedSources(["namespace App; public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));"]),
                    new ParsedSources(
                        [
                            "global using Steps.Photos;",
                            "namespace Steps.Photos; /// <summary>The photo gone.</summary>\npublic sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });"
                        ]
                    ),
                    new SourceCompilation("Eluvion", [])
                        .Value()
                ).Value()
            )["PostDeletion"]
                .Rings[1]
                .Doc
        );

    [Fact]
    public void LeavesTheUsingsOfTheAppOutOfTheSteps() =>
        Assert.Equal(
            ["branch uses"],
            new UseCaseChains(
                new AppCompilation(
                    new ParsedSources(
                        [
                            "global using Steps; global using Steps.Writing;",
                            "namespace App; public sealed class Tagging(Tag tag, IBranch branch) : UseCaseEnvelope<Tag>(tag.AsSeed().Trigger(new Kept(branch)));"
                        ]
                    ),
                    new ParsedSources(
                        [
                            "namespace Steps; public sealed class Kept(IBranch branch) : TriggerEnvelope(new Written(branch));",
                            "namespace Steps.Writing; public sealed class Written(IBranch branch) : TriggerEnvelope(() => branch.Commit());"
                        ]
                    ),
                    new SourceCompilation("Eluvion", [])
                        .Value()
                ).Value()
            )["Tagging"]
                .Rings[1]
                .Touches
                .AsMapped(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void FindsAStepThatStandsInTheStepsAlone() =>
        Assert.Equal(
            new Doc("Gone(Store repo)", "The post gone."),
            new UseCaseChains(
                new AppCompilation(
                    new ParsedSources(["using Steps; namespace App; public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));"]),
                    new ParsedSources(["namespace Steps; /// <summary>The post gone.</summary>\npublic sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });"]),
                    new SourceCompilation("Eluvion", [])
                        .Value()
                ).Value()
            )["PostDeletion"]
                .Rings[1]
                .Doc
        );

    [Fact]
    public void FindsAStepWhoseSourceTheAppHoldsToo() =>
        Assert.Equal(
            new Doc("Gone(Store repo)", "The post gone."),
            new UseCaseChains(
                new AppCompilation(
                    new ParsedSources(
                        [
                            "namespace App; public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));",
                            "namespace App; /// <summary>The post gone.</summary>\npublic sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });"
                        ]
                    ),
                    new ParsedSources(["namespace App; /// <summary>The post gone.</summary>\npublic sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });"]),
                    new SourceCompilation("Eluvion", [])
                        .Value()
                ).Value()
            )["PostDeletion"]
                .Rings[1]
                .Doc
        );
}
