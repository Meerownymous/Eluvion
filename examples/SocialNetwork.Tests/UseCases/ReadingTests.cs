using Apia;
using Apia.StandIn;
using Apia.Test.Shared.Seeding;
using SocialNetwork.Tests.Scenarios;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Comments.ByPost;
using SocialNetwork.Discussion.UseCases.Likes;
using SocialNetwork.Discussion.UseCases.Likes.CountByPost;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Discussion.UseCases.Posts.Feed;
using SocialNetwork.SocialGraph.UseCases.Follows;
using SocialNetwork.SocialGraph.UseCases.Follows.CountByMember;

namespace SocialNetwork.Tests.UseCases;

public sealed class CommentsByPostTests
{
    [Fact]
    public async Task ListsTheCommentsOnThePostOldestFirst()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(
            new GreetingPost(postId, new BelongingComment("later", Noon.On(3)), new BelongingComment("sooner", Noon.On(2))),
            new GreetingPost(Guid.NewGuid(), new BelongingComment("elsewhere", Noon.On(2)))
        ).Plant(memory);
        Assert.Equal(
            ["sooner", "later"],
            (await new CommentsByPost(new(postId), memory.Recall()).Yield()).AsT0.Select(comment => comment.Text)
        );
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
        => Assert.True((await new CommentsByPost(new(Guid.NewGuid()), new StandInMemory(SocialNetworkIds.Of).Recall()).Yield()).IsT1);
}

public sealed class LikeCountByPostTests
{
    [Fact]
    public async Task CountsTheLikesOfThePost()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(
            new GreetingPost(postId, new BelongingLikes(2)),
            new GreetingPost(Guid.NewGuid(), new BelongingLikes(1))
        ).Plant(memory);
        Assert.Equal(2, await new LikeCountByPost(new(postId), memory.Recall()).Yield());
    }
}

public sealed class FollowerCountByMemberTests
{
    [Fact]
    public async Task CountsEveryFollowerOfTheMember()
    {
        var ada = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(
            new Seed<Follow>(new Follow(Guid.NewGuid(), Guid.NewGuid(), ada)),
            new Seed<Follow>(new Follow(Guid.NewGuid(), Guid.NewGuid(), ada)),
            new Seed<Follow>(new Follow(Guid.NewGuid(), ada, Guid.NewGuid()))
        ).Plant(memory);
        Assert.Equal(2, await new FollowerCountByMember(new(ada), memory.Recall()).Yield());
    }
}

public sealed class FeedByMemberTests
{
    [Fact]
    public async Task ListsThePostsOfEveryoneTheMemberFollowsNewestFirst()
    {
        var reader = Guid.NewGuid();
        var ada = Guid.NewGuid();
        var grace = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(
            new Seed<Follow>(new Follow(Guid.NewGuid(), reader, ada)),
            new Seed<Follow>(new Follow(Guid.NewGuid(), reader, grace)),
            new Seed<Post>(new Post(Guid.NewGuid(), ada, "ada's", Noon.On(2))),
            new Seed<Post>(new Post(Guid.NewGuid(), grace, "grace's", Noon.On(3)))
        ).Plant(memory);
        Assert.Equal(
            ["grace's", "ada's"],
            (await new FeedByMember(new(reader), memory.Recall()).Yield()).Select(post => post.Text)
        );
    }

    [Fact]
    public async Task LeavesOutThePostsOfEveryoneElse()
    {
        var reader = Guid.NewGuid();
var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Seed<Post>(new Post(Guid.NewGuid(), Guid.NewGuid(), "other's", Noon.On(2))).Plant(memory);
        Assert.Empty(await new FeedByMember(new(reader), memory.Recall()).Yield());
    }

    [Fact]
    public async Task LeavesOutWhomTheMemberFollows()
    {
        var reader = Guid.NewGuid();
        var ada = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(
            new Seed<Follow>(new Follow(Guid.NewGuid(), ada, reader)),
            new Seed<Post>(new Post(Guid.NewGuid(), ada, "ada's", Noon.On(2)))
        ).Plant(memory);
        Assert.Empty(await new FeedByMember(new(reader), memory.Recall()).Yield());
    }
}
