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
                new ParsedSources(
                    [
                        "public sealed record Tag(string Name);",
                        "/// <summary>The tag of a post.</summary>\npublic sealed record Tag(string Name);",
                        "/// <summary>The tag of a photo.</summary>\npublic sealed record Tag(string Name);"
                    ]
                )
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
                new ParsedSources(
                    [
                        """
                        public sealed partial class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
                        /// <summary>The post kept in the repo.</summary>
                        public sealed partial class InRepo;
                        """
                    ]
                )
            )["InRepo"]
                .Sig
        );
}
