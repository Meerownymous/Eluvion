using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using Apia.StandIn.Seeding;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        using var picture = new Pictured("Adds the like of the member to the post");
        await new PostLiking(
            new(member, postId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            [(member, postId)],
            await memory.Entities<Like>()
                .All()
                .Select(like => (like.MemberId, like.PostId))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersAlreadyLikedWhenTheMemberLikesThePostAgain()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        var wish = new PostLiking.Wish(Guid.NewGuid(), postId);
        await new PostLiking(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers already liked when the member likes the post again");
        Assert.True(
            (await new PostLiking(
                wish,
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                alreadyLiked => true
            )
        );
    }

    [Fact]
    public async Task KeepsOneLikeWhenTheMemberLikesThePostAgain()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        var wish = new PostLiking.Wish(Guid.NewGuid(), postId);
        await new PostLiking(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Keeps one like when the member likes the post again");
        await new PostLiking(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            1,
            await memory.Entities<Like>()
                .All()
                .CountAsync()
        );
    }

    [Fact]
    public async Task AnswersTheLikeWhenTheMemberLikesAnotherPost()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var member = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new GreetingPost(first),
            new GreetingPost(second)
        ).Plant(memory);
        await new PostLiking(
            new(member, first),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers the like when the member likes another post");
        Assert.True(
            (await new PostLiking(
                new(member, second),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                like => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
    {
        using var picture = new Pictured("Answers no such post when there is none");
        Assert.True(
            (await new PostLiking(
                new(Guid.NewGuid(), Guid.NewGuid()),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoLikeWhenThereIsNoPost()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Leaves no like when there is no post");
        await new PostLiking(
            new(Guid.NewGuid(), Guid.NewGuid()),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Like>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersAlreadyLikedWhereAnotherRunCommittedTheLikeFirst()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        using var picture = new Pictured("Answers already liked where another run committed the like first");
        Assert.True(
            (await new PostLiking(
                new(Guid.NewGuid(), postId),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                alreadyLiked => true
            )
        );
    }
}
