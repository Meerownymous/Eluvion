using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class SourceModelsTests
{
    [Fact]
    public void AnswersWithTheModelItAnsweredWithBefore()
    {
        var sources = new SourceCompilation(
            "App",
            new ParsedSources(["public sealed record Post(string Title);"])
        ).Value();
        var models = new SourceModels(sources);
        Assert.Same(
            models[sources.SyntaxTrees.Single()]
                .Single(),
            models[sources.SyntaxTrees.Single()]
                .Single()
        );
    }
}
