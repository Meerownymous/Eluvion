using Eluvion.Pictures;
using Xunit;

namespace Blog.Tests;

public sealed class PostCreationTests
{
    [Fact]
    public async Task StoresThePost()
    {
        var posts = new Store<Post>();
        using var picture = new Pictured("Create a post");
        await new PostCreation(
            """{"Title":"Hello","Text":"World"}""",
            "ada",
            new Store<User> { Items = { new User("ada") } },
            posts,
            new Store<Post>(),
            new Log()
        ).Yield();
        Assert.Single(posts.Items);
    }

    [Fact]
    public async Task RefusesAPostWithoutTitle()
    {
        using var picture = new Pictured("Post without a title");
        Assert.NotNull(
            await Record.ExceptionAsync(() =>
                new PostCreation(
                    """{"Title":"","Text":"World"}""",
                    "ada",
                    new Store<User> { Items = { new User("ada") } },
                    new Store<Post>(),
                    new Store<Post>(),
                    new Log()
                ).Yield()
            )
        );
    }
}

public sealed class PostsDeletionTests
{
    [Fact]
    public async Task DeletesThePostsOfTheUser()
    {
        var posts = new Store<Post> { Items = { new Post(1, "a", "ada"), new Post(2, "b", "bob"), new Post(3, "c", "ada") } };
        using var picture = new Pictured("Delete several posts");
        await new PostsDeletion(
            new UserId("ada"),
            new User("ada"),
            posts
        ).Yield();
        Assert.Equal(
            [2],
            posts.Items.Select(post => post.No)
        );
    }
}

public sealed class PostsIndexingTests
{
    [Fact]
    public async Task NotesThatNothingWasFound()
    {
        var log = new Log();
        using var picture = new Pictured("Nothing to find");
        await new PostsIndexing(
            new UserId("ada"),
            new Store<Post>(),
            new Store<Post>(),
            new Store<Post>(),
            log
        ).Yield();
        Assert.Equal(["nothing"], log.Lines);
    }
}

public sealed class OrderApprovalTests
{
    [Fact]
    public async Task ApprovesTheOrder()
    {
        using var picture = new Pictured("Approve an order");
        Assert.True(
            (await new OrderApproval(
                new OrderId(7),
                new Store<Order> { Items = { new Order(7, false) } },
                new Log(),
                new Log(),
                new Log(),
                new Log(),
                "eve"
            ).Yield()
            ).Approved
        );
    }

    [Fact]
    public async Task RefundsWhereStoringFails()
    {
        var psp = new Log();
        using (new Pictured("Approval that fails"))
            await Record.ExceptionAsync(() =>
                new OrderApproval(
                    new OrderId(7),
                    new Store<Order> { Items = { new Order(7, false) }, Broken = true },
                    new Log(),
                    psp,
                    new Log(),
                    new Log(),
                    "eve"
                ).Yield()
            );
        Assert.Equal(["charged", "refunded"], psp.Lines);
    }
}
