using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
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
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            namespace App;
                            public sealed class TagOfWish(PostTagging.Wish wish) : SeedEnvelope<Tag>(new Tag(wish.PostId, wish.Label));
                            public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(new TagOfWish(wish))
                            {
                                public sealed record Wish(Guid PostId, string Label);
                            }
                            public sealed record Wish(int Other);
                            """
                        )
                    ]
                ),
                SyntaxFactory.ParseExpression("new TagOfWish(wish)"),
                "App"
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {string.Join(", ", part.Fields)} }}")
                .Single()
        );

    [Fact]
    public void BuildsAWishMadeASeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            new SeedParts(
                new SourceDeclarations(
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            namespace App;
                            public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()))
                            {
                                public sealed record Wish(Guid PostId, string Label);
                            }
                            public sealed record Wish(int Other);
                            """
                        )
                    ]
                ),
                SyntaxFactory.ParseExpression("wish.AsSeed()"),
                "App",
                new Dictionary<string, string> { ["wish"] = "PostTagging.Wish", ["branch"] = "IBranch" }
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {string.Join(", ", part.Fields)} }}")
                .Single()
        );
}
