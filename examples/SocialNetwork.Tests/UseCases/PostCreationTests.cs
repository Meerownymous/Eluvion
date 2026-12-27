using Eluvion.UseCase;
using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Discussion.UseCases.Posts.Creation;

namespace SocialNetwork.Tests.UseCases;

public sealed class PostCreationTests
{
    [Fact]
    public async Task PostsTheTextOfTheMemberAtThisMoment()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        var author = Guid.NewGuid();
        await new PostCreation(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Pictured("Posts the text of the member at this moment")
            .Yield(new(author, "Hello"));
        Assert.Equal(
            [
                (
                    author,
                    "Hello",
                    new JanuaryNoon(2)
                        .Value()
                )
            ],
            await memory.Entities<Post>()
                .All()
                .Select(post => (post.AuthorId, post.Text, post.PostedAt))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task PostsOneTextTwiceWhenTheMemberWishesItTwice()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        var authorId = Guid.NewGuid();
        await new PostCreation(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Yield(new(authorId, "Hello"));
        await new PostCreation(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Pictured("Posts one text twice when the member wishes it twice")
            .Yield(new(authorId, "Hello"));
        Assert.Equal(
            2,
            await memory.Entities<Post>()
                .All()
                .CountAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWhenTheTextIsBlank()
    {
        Assert.True(
            (await new PostCreation(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Is unacceptable when the text is blank")
                .Yield(new(Guid.NewGuid(), " "))
            ).Match(_ => false, unacceptable => true, _ => false)
        );
    }

    [Fact]
    public async Task LeavesNoPostWhenTheTextIsBlank()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PostCreation(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Pictured("Leaves no post when the text is blank")
            .Yield(new(Guid.NewGuid(), " "));
        Assert.Empty(
            await memory.Entities<Post>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        Assert.True(
            (await new PostCreation(
                new StaleAnsweringMemorizing(
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(Guid.NewGuid(), "Hello"))
            ).Match(_ => false, _ => false, stale => true)
        );
    }
}
