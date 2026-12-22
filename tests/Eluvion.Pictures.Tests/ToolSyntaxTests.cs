using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class MadeClassAnswerTests
{
    [Fact]
    public void NamesAGenericClassWithoutWhatItIsOf() =>
        Assert.Equal(
            "CommittedBranch",
            new MadeClassAnswer()
                .Of(
                    SyntaxFactory.ParseTypeName("Apia.CommittedBranch<Post>")
                )
        );

    [Fact]
    public void WritesAnythingElseAsItStands() =>
        Assert.Equal(
            "int[]",
            new MadeClassAnswer()
                .Of(
                    SyntaxFactory.ParseTypeName("int[]")
                )
        );
}

public sealed class WrittenAnswerTests
{
    [Fact]
    public void WritesAListAsWhatItHolds() =>
        Assert.Equal(
            "Comment[]",
            new WrittenAnswer()
                .Of(
                    SyntaxFactory.ParseTypeName("IReadOnlyList<Discussion.Comment>")
                )
        );

    [Fact]
    public void WritesAGenericNameWithWhatItIsOf() =>
        Assert.Equal(
            "OneOf<Post, Stale>",
            new WrittenAnswer()
                .Of(
                    SyntaxFactory.ParseTypeName("OneOf<Post, Apia.Stale>")
                )
        );
}

public sealed class SummaryWordsTests
{
    [Fact]
    public void ReadsTheWordsOfTheSummary() =>
        Assert.Equal(
            "A seed of a Post.",
            new SummaryWords(
                CSharpSyntaxTree.ParseText(
                    """
                    /// <summary>A seed of a <see cref="Blog.Post"/>.</summary>
                    public sealed class Posted;
                    """
                ).GetRoot()
                    .DescendantNodes()
                    .OfType<ClassDeclarationSyntax>()
                    .Single()
            ).Single()
        );

}

public sealed class DocWordsAnswerTests
{
    [Fact]
    public void WritesAReferenceByTheLastPartOfItsName() =>
        Assert.Equal(
            "Post",
            new DocWordsAnswer()
                .Of(
                    CSharpSyntaxTree.ParseText(
                        """
                        /// <see cref="Blog.Post"/>
                        public sealed class Posted;
                        """
                    ).GetRoot()
                        .DescendantNodes(descendIntoTrivia: true)
                        .OfType<XmlEmptyElementSyntax>()
                        .Single()
                )
        );

    [Fact]
    public void HasNoWordsForAnythingElse() =>
        Assert.Equal(
            "",
            new DocWordsAnswer()
                .Of(
                    SyntaxFactory.ParseTypeName("Post")
                )
        );
}

public sealed class PageJsonTests
{
    [Fact]
    public void LeavesOutWhatARingDoesNotHave() =>
        Assert.Equal(
            """{"n":"InRepo","k":"effect","c":".Effect(new InRepo(repo))"}""",
            new PageJson<Ring>(
                new Ring("InRepo", "effect", ".Effect(new InRepo(repo))", new Doc(), new Doc(), [], [], [], [])
            ).Node()
                ?.ToJsonString()
        );

    [Fact]
    public void LeavesOutAnEmptyPropertyThatIsIgnoredOnlyAtItsDefault() =>
        Assert.Equal(
            """{"Title":"Draft"}""",
            new PageJson<TaggedPost>(
                new TaggedPost("Draft", [])
            ).Node()
                ?.ToJsonString()
        );
}

public sealed class EmbeddedTextTests
{
    [Fact]
    public void ReadsATemplateThatTravelsInsideTheTool() =>
        Assert.Contains(
            "{{TITLE}}",
            new EmbeddedText("templates/overview.html")
                .Text()
        );

    [Fact]
    public void FailsWhereNoSuchResourceTravels() =>
        Assert.NotNull(
            Record.Exception(() =>
                new EmbeddedText("templates/none.html")
                    .Text()
            )
        );
}
