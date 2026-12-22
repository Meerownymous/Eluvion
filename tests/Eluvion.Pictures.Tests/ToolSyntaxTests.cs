using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.IO;
using Tonga.Text;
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
            "A seed of an Order.",
            new SummaryWords(
                CSharpSyntaxTree.ParseText(
                    """
                    /// <summary>A seed of an <see cref="Orders.Order"/>.</summary>
                    public sealed class Ordered;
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
            "Order",
            new DocWordsAnswer()
                .Of(
                    CSharpSyntaxTree.ParseText(
                        """
                        /// <see cref="Orders.Order"/>
                        public sealed class Ordered;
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

public sealed class AsDrawingTests
{
    [Fact]
    public void LeavesOutWhatARingDoesNotHave() =>
        Assert.Equal(
            """{"n":"InRepo","k":"effect","c":".Effect(new InRepo(repo))"}""",
            new AsDrawing<Ring>(new Ring("InRepo", "effect", ".Effect(new InRepo(repo))"))
                .Json()
                ?.ToJsonString()
        );

    [Fact]
    public void LeavesOutAnEmptyPropertyThatIsIgnoredOnlyAtItsDefault() =>
        Assert.Equal(
            """{"Title":"Draft"}""",
            new AsDrawing<TaggedPost>(new TaggedPost("Draft", []))
                .Json()
                ?.ToJsonString()
        );
}

public sealed class ToolTemplatesTests
{
    [Fact]
    public void ReadsATemplateThatTravelsInsideTheTool() =>
        Assert.Contains(
            "{{TITLE}}",
            new Resource("Templates/overview.html", typeof(OverviewPage))
                .AsText()
                .Str()
        );

    [Fact]
    public void FailsWhereNoSuchResourceTravels() =>
        Assert.NotNull(
            Record.Exception(() =>
                new Resource("Templates/none.html", typeof(OverviewPage))
                    .AsText()
                    .Str()
            )
        );
}

public sealed class ParsedSourcesTests
{
    [Fact]
    public void ListsATreeForEverySourceItIsGiven() =>
        Assert.Equal(
            ["Ordered", "Paid"],
            new ParsedSources(["public sealed class Ordered;", "public sealed class Paid;"])
                .SelectMany(tree =>
                    tree.GetRoot()
                        .DescendantNodes()
                        .OfType<ClassDeclarationSyntax>()
                ).Select(declared => declared.Identifier.Text)
        );
}
