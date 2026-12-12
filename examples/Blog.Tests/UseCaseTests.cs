using Eluvion.Pictures;
using Xunit;

namespace Blog.Tests;

public sealed class PostCreationTests
{
    [Fact]
    public async Task StoresThePost()
    {
        var posts = new Store<Post>();
        await new Pictured<Post>("Create a post", Creation("""{"Title":"Hello","Text":"World"}""", posts)).Yield();
        Assert.Single(posts.Items);
    }

    [Fact]
    public async Task RefusesAPostWithoutTitle()
        => Assert.NotNull(
            await Record.ExceptionAsync(
                () => new Pictured<Post>("Post without a title", Creation("""{"Title":"","Text":"World"}""", new Store<Post>())).Yield()
            )
        );

    private static PostCreation Creation(string body, Store<Post> posts) =>
        new(body, "ada", new Store<User> { Items = { new User("ada") } }, posts, new Store<Post>(), new Log());
}

public sealed class PostsDeletionTests
{
    [Fact]
    public async Task DeletesThePostsOfTheUser()
    {
        var posts = new Store<Post> { Items = { new Post(1, "a", "ada"), new Post(2, "b", "bob"), new Post(3, "c", "ada") } };
        await new Pictured<IEnumerable<Post>>("Delete several posts", new PostsDeletion(new UserId("ada"), new User("ada"), posts)).Yield();
        Assert.Equal([2], posts.Items.Select(post => post.No));
    }
}

public sealed class PostsIndexingTests
{
    [Fact]
    public async Task NotesThatNothingWasFound()
    {
        var log = new Log();
        await new Pictured<IEnumerable<Post>>(
            "Nothing to find",
            new PostsIndexing(new UserId("ada"), new Store<Post>(), new Store<Post>(), new Store<Post>(), log)
        ).Yield();
        Assert.Equal(["nothing"], log.Lines);
    }
}

public sealed class OrderApprovalTests
{
    [Fact]
    public async Task ApprovesTheOrder()
        => Assert.True(
            (await new Pictured<Order>("Approve an order", Approval(new Store<Order> { Items = { new Order(7, false) } }, new Log())).Yield()).Approved
        );

    [Fact]
    public async Task RefundsWhereStoringFails()
    {
        var psp = new Log();
        await Record.ExceptionAsync(
            () => new Pictured<Order>("Approval that fails", Approval(new Store<Order> { Items = { new Order(7, false) }, Broken = true }, psp)).Yield()
        );
        Assert.Equal(["charged", "refunded"], psp.Lines);
    }

    private static OrderApproval Approval(Store<Order> orders, Log psp) =>
        new(new OrderId(7), orders, new Log(), psp, new Log(), new Log(), "eve");
}
