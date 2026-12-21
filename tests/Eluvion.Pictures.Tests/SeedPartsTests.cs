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
                            public sealed class WishedTag(PostTagging.Wish wish) : SeedEnvelope<Tag>(new Tag(wish.PostId, wish.Label));
                            public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : SeedEnvelope<Tag>(new WishedTag(wish))
                            {
                                public sealed record Wish(Guid PostId, string Label);
                            }
                            public sealed record Wish(int Other);
                            """
                        )
                    ]
                ),
                SyntaxFactory.ParseExpression("new WishedTag(wish)"),
                "App"
            ).Select(part => $"{part.Parameter}: {part.ClassName} {{ {string.Join(", ", part.Fields)} }}")
                .Single()
        );
}
