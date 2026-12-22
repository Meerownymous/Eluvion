using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.IO;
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
    public void NamesTheClassAnExpressionMakes() =>
        Assert.Equal(
            "CommittedBranch",
            new MadeClassAnswer()
                .Of(
                    SyntaxFactory.ParseExpression("new Apia.CommittedBranch<Post>(branch)")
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
                .Str()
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

    [Fact]
    public void ReadsTheFilesOfAFolderByTheirNames()
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "Paid.cs"),
            "// Paid"
        );
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "Ordered.cs"),
            "// Ordered"
        );
        Assert.Equal(
            ["// Ordered", "// Paid"],
            new ParsedSources(folder.Value().FullName)
                .Select(tree => $"{tree}")
        );
    }

    [Theory]
    [InlineData("bin")]
    [InlineData("obj")]
    public void LeavesOutWhatABuildWrites(string built)
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(
                folder.Value()
                    .CreateSubdirectory(built)
                    .FullName,
                "Ordered.cs"
            ),
            "// Ordered"
        );
        Assert.Empty(
            new ParsedSources(folder.Value().FullName)
        );
    }
}
