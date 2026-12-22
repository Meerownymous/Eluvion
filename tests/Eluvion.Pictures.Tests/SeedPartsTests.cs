using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Text;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class SeedPartsTests
{
    [Fact]
    public void BuildsTheSeedFromTheFieldsOfItsWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            new SeedParts(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            namespace App;
                            public sealed class TagOfWish(PostTagging.Wish wish) : SeedEnvelope<Tag>(new Tag(wish.PostId, wish.Label));
                            public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(new TagOfWish(wish))
                            {
                                public sealed record Wish(Guid PostId, string Label);
                            }
                            public sealed record Wish(int Other);
                            """
                        ]
                    )
                ),
                SyntaxFactory.ParseExpression("new TagOfWish(wish)")
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {new Joined(", ", part.Fields).Str()} }}")
                .Single()
        );

    [Fact]
    public void BuildsAWishMadeASeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            new SeedParts(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            namespace App;
                            public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()))
                            {
                                public sealed record Wish(Guid PostId, string Label);
                            }
                            public sealed record Wish(int Other);
                            """
                        ]
                    )
                ),
                SyntaxFactory.ParseExpression("wish.AsSeed()"),
                new Dictionary<string, string> { ["wish"] = "PostTagging.Wish", ["branch"] = "IBranch" }
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {new Joined(", ", part.Fields).Str()} }}")
                .Single()
        );

    [Fact]
    public void ReadsTheFieldsOfAWishThatMayBeMissing() =>
        Assert.Equal(
            ["string Label"],
            new SeedParts(
                new SourceDeclarations(new WishSources()),
                SyntaxFactory.ParseExpression("wish.AsSeed()"),
                new Dictionary<string, string> { ["wish"] = "PostTagging.Wish?" }
            ).Single()
                .Fields
        );

    [Fact]
    public void ReadsTheFieldsBesideTheDocumentedPartOfAWish() =>
        Assert.Equal(
            ["string Label"],
            new SeedParts(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                public sealed partial record Wish(string Label);
                                /// <summary>The tag wished for.</summary>
                                public sealed partial record Wish;
                                """
                            ]
                        )
                    ),
                    ""
                ),
                SyntaxFactory.ParseExpression("wish.AsSeed()"),
                new Dictionary<string, string> { ["wish"] = "Wish" }
            ).Single()
                .Fields
        );
}
