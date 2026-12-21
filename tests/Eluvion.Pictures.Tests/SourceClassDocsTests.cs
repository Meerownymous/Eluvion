using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class SourceClassDocsTests
{
    [Fact]
    public async Task AnswersTheDocOfAClassByItsName() =>
        Assert.Equal(
            new Doc("WrittenPost(string text)", "A post written from an authored command."),
            (
                await new PostClassDocs()
                    .Yield()
            )["WrittenPost"]
        );

    [Fact]
    public async Task HoldsNoClassWithoutADoc() =>
        Assert.False(
            (
                await new PostClassDocs()
                    .Yield()
            ).ContainsKey("Undocumented")
        );

    [Fact]
    public async Task ListsTheClassesThatHaveADoc() =>
        Assert.Equal(
            ["Tag", "WrittenPost"],
            (
                await new PostClassDocs()
                    .Yield()
            ).Keys
                .Order()
        );
}
