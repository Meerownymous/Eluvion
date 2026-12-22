using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ClassDocsTests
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
    public async Task AnswersAnEmptyDocForAClassWithoutOne() =>
        Assert.Equal(
            new Doc(),
            (
                await new PostClassDocs()
                    .Yield()
            )["Undocumented"]
        );

    [Fact]
    public void AnswersTheFirstDocWhereSeveralClassesShareAName() =>
        Assert.Equal(
            "The tag of a post.",
            new ClassDocs(
                new SourceCompilation(
                    "App",
                    new ParsedSources(
                        [
                            "namespace Posts;\npublic sealed partial record Tag(string Name);",
                            "namespace Posts;\n/// <summary>The tag of a post.</summary>\npublic sealed partial record Tag;",
                            "namespace Photos;\n/// <summary>The tag of a photo.</summary>\npublic sealed record Tag(string Name);"
                        ]
                    )
                ).Value()
            )["Tag"]
                .Txt
        );

    [Fact]
    public async Task AnswersTheDocOfARecordByItsName() =>
        Assert.Equal(
            new Doc("Tag(string Name)", "The tag of a post."),
            (
                await new PostClassDocs()
                    .Yield()
            )["Tag"]
        );

    [Fact]
    public void WritesTheParametersBesideTheDocumentedPartOfAClass() =>
        Assert.Equal(
            "InRepo(Store repo)",
            new ClassDocs(
                new SourceCompilation(
                    "App",
                    new PartialClassSources()
                ).Value()
            )["InRepo"]
                .Sig
        );

    [Theory]
    [InlineData(".AsSeed()")]
    [InlineData("AtLeast")]
    [InlineData("CraftSwitch")]
    [InlineData("Drained")]
    [InlineData("Matching")]
    [InlineData("Spread")]
    public void AnswersTheDocOfWhatACallOfEluvionStandsFor(string name) =>
        Assert.NotEqual(
            new Doc(),
            new ClassDocs(
                new SourceCompilation(
                    "Eluvion",
                    new ParsedSources()
                ).Value()
            )[name]
        );

    [Fact]
    public void DescribesASeedByTheFirstOfTheGivenSmarts() =>
        Assert.Equal(
            "The seed of the app.",
            new ClassDocs(
                new ParsedSources(
                    [
                        "public static class PostSmarts { /// <summary>The seed of the app.</summary>\npublic static ISeed<Post> AsSeed(this Post post) => new PostSeed(post); }"
                    ]
                ),
                new SourceCompilation(
                    "Eluvion",
                    new ParsedSources()
                ).Value()
            )[".AsSeed()"]
                .Txt
        );
}
