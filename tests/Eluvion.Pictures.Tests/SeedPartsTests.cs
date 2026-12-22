using Tonga.Text;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class SeedPartsTests
{
    [Fact]
    public async Task BuildsTheSeedFromTheFieldsOfItsWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            (
                await new ReadChain(
                    "PostTagging",
                    """
                    namespace App;
                    public sealed class TagOfWish(PostTagging.Wish wish) : SeedEnvelope<Tag>(new Tag(wish.PostId, wish.Label));
                    public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(new TagOfWish(wish).Effect(new InBranch<Tag>(branch)))
                    {
                        public sealed record Wish(Guid PostId, string Label);
                    }
                    public sealed record Wish(int Other);
                    """
                ).Yield()
            ).Rings[0]
                .Parts
                .Select(part => $"{part.Parameter}: {part.ClassName} {{ {new Joined(", ", part.Fields).Str()} }}")
                .Single()
        );

    [Fact]
    public async Task BuildsAWishMadeASeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            "wish: Wish { Guid PostId, string Label }",
            (
                await new ReadChain(
                    "PostTagging",
                    """
                    namespace App;
                    public sealed class PostTagging(PostTagging.Wish wish, IBranch branch) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()))
                    {
                        public sealed record Wish(Guid PostId, string Label);
                    }
                    public sealed record Wish(int Other);
                    """
                ).Yield()
            ).Rings[0]
                .Parts
                .Select(part => $"{part.Parameter}: {part.ClassName} {{ {new Joined(", ", part.Fields).Str()} }}")
                .Single()
        );

    [Fact]
    public async Task ReadsTheFieldsOfAWishThatMayBeMissing() =>
        Assert.Equal(
            ["string Label"],
            (
                await new ReadChain(
                    "PostTagging",
                    """
                    namespace App;
                    public sealed class PostDeletion
                    {
                        public sealed record Wish(Guid PostId);
                    }
                    public sealed class PostTagging(PostTagging.Wish? wish) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()))
                    {
                        public sealed record Wish(string Label);
                    }
                    """
                ).Yield()
            ).Rings[0]
                .Parts
                .Single()
                .Fields
        );

    [Fact]
    public async Task ReadsTheFieldsBesideTheDocumentedPartOfAWish() =>
        Assert.Equal(
            ["string Label"],
            (
                await new ReadChain(
                    "PostTagging",
                    """
                    /// <summary>The tag wished for.</summary>
                    public sealed partial record Wish;
                    public sealed partial record Wish(string Label);
                    public sealed class PostTagging(Wish wish) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()));
                    """
                ).Yield()
            ).Rings[0]
                .Parts
                .Single()
                .Fields
        );

    [Theory]
    [InlineData("Box.Wish", "string Label")]
    [InlineData("Box<Tag>.Wish", "T Held")]
    public async Task ReadsTheFieldsOfAWishOfTheClassOfAsManyArguments(string wish, string field) =>
        Assert.Equal(
            [field],
            (
                await new ReadChain(
                    "Tagging",
                    $$"""
                    public sealed class Box<T> { public sealed record Wish(T Held); }
                    public sealed class Box { public sealed record Wish(string Label); }
                    public sealed class Tagging({{wish}} wish) : UseCaseEnvelope<Tag>(wish.AsSeed().Craft(new WishAsTag()));
                    """
                ).Yield()
            ).Rings[0]
                .Parts
                .Single()
                .Fields
        );
}
