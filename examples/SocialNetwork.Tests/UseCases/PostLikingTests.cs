using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using Apia.Test.Shared.Seeding;
using SocialNetwork.Tests.Scenarios;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Discussion.UseCases.Likes;
using SocialNetwork.Discussion.UseCases.Posts.Liking;

namespace SocialNetwork.Tests.UseCases;

public sealed class PostLikingTests
{
    [Fact]
    public async Task AddsTheLikeOfTheMemberToThePost()
    {
        var postId = Guid.NewGuid();
        var member = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        await new PostLiking(new(member, postId), memory.Branches().Branch()).Pictured("Adds the like of the member to the post").Yield();
        Assert.Equal(
            [(member, postId)],
            await memory.All<Like>().Select(like => (like.MemberId, like.PostId)).ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersAlreadyLikedWhenTheMemberLikesThePostAgain()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        var wish = new PostLiking.Wish(Guid.NewGuid(), postId);
        await new PostLiking(wish, memory.Branches().Branch()).Yield();
        Assert.True((await new PostLiking(wish, memory.Branches().Branch()).Pictured("Answers already liked when the member likes the post again").Yield()).IsT2);
    }

    [Fact]
    public async Task KeepsOneLikeWhenTheMemberLikesThePostAgain()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        var wish = new PostLiking.Wish(Guid.NewGuid(), postId);
        await new PostLiking(wish, memory.Branches().Branch()).Yield();
        await new PostLiking(wish, memory.Branches().Branch()).Pictured("Keeps one like when the member likes the post again").Yield();
        Assert.Equal(1, await memory.All<Like>().CountAsync());
    }

    [Fact]
    public async Task AnswersTheLikeWhenTheMemberLikesAnotherPost()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var member = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new Scenario(new GreetingPost(first), new GreetingPost(second)).Plant(memory);
        await new PostLiking(new(member, first), memory.Branches().Branch()).Yield();
        Assert.True((await new PostLiking(new(member, second), memory.Branches().Branch()).Pictured("Answers the like when the member likes another post").Yield()).IsT0);
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
        => Assert.True(
            (await new PostLiking(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory(SocialNetworkIds.Of).Branches().Branch()).Pictured("Answers no such post when there is none").Yield()).IsT1
        );

    [Fact]
    public async Task LeavesNoLikeWhenThereIsNoPost()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new PostLiking(new(Guid.NewGuid(), Guid.NewGuid()), memory.Branches().Branch()).Pictured("Leaves no like when there is no post").Yield();
        Assert.Empty(await memory.All<Like>().ToListAsync());
    }

    [Fact]
    public async Task AnswersAlreadyLikedWhereAnotherRunCommittedTheLikeFirst()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        Assert.True(
            (await new PostLiking(new(Guid.NewGuid(), postId), new StaleBranches(memory.Branches()).Branch()).Pictured("Answers already liked where another run committed the like first").Yield()).IsT2
        );
    }
}
