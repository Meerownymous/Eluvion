using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class MadeClassTests
{
    [Fact]
    public void NamesAGenericClassWithoutItsTypes() =>
        Assert.Equal(
            "CommittedBranch",
            new MadeClass()
                .Of(
                    SyntaxFactory.ParseTypeName("Apia.CommittedBranch<Post>")
                )
        );

    [Fact]
    public void WritesAnyOtherTypeAsItStands() =>
        Assert.Equal(
            "int[]",
            new MadeClass()
                .Of(
                    SyntaxFactory.ParseTypeName("int[]")
                )
        );
}

public sealed class WrittenTypeTests
{
    [Fact]
    public void WritesAListAsWhatItHolds() =>
        Assert.Equal(
            "Comment[]",
            new WrittenType()
                .Of(
                    SyntaxFactory.ParseTypeName("IReadOnlyList<Discussion.Comment>")
                )
        );

    [Fact]
    public void WritesAGenericTypeWithWhatItIsOf() =>
        Assert.Equal(
            "OneOf<Post, Stale>",
            new WrittenType()
                .Of(
                    SyntaxFactory.ParseTypeName("OneOf<Post, Apia.Stale>")
                )
        );
}

public sealed class DocWordsTests
{
    [Fact]
    public void WritesAReferenceByTheLastPartOfItsName() =>
        Assert.Equal(
            "A seed of a Post.",
            Docs.Summary(
                CSharpSyntaxTree.ParseText(
                    """
                    /// <summary>A seed of a <see cref="Blog.Post"/>.</summary>
                    public sealed class Posted;
                    """
                )
                    .GetRoot()
                    .DescendantNodes()
                    .OfType<ClassDeclarationSyntax>()
                    .Single()
            )
                .Single()
        );

    [Fact]
    public void HasNoWordsForAnythingElse() =>
        Assert.Equal(
            "",
            new DocWords()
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
                new Ring("InRepo", "effect", ".Effect(new InRepo(repo))")
            )
                .Node()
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
