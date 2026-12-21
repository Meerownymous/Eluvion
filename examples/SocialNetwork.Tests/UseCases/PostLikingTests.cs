using Eluvion.UseCase;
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
        await new PostLiking(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Adds the like of the member to the post")
            .Yield(new(member, postId));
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
        var memberId = Guid.NewGuid();
        await new PostLiking(
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(memberId, postId));
        Assert.True(
            (await new PostLiking(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers already liked when the member likes the post again")
                .Yield(new(memberId, postId))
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
        var memberId = Guid.NewGuid();
        await new PostLiking(
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(memberId, postId));
        await new PostLiking(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Keeps one like when the member likes the post again")
            .Yield(new(memberId, postId));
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(member, first));
        Assert.True(
            (await new PostLiking(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers the like when the member likes another post")
                .Yield(new(member, second))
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
        Assert.True(
            (await new PostLiking(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Answers no such post when there is none")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid()))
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
        await new PostLiking(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Leaves no like when there is no post")
            .Yield(new(Guid.NewGuid(), Guid.NewGuid()));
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
        Assert.True(
            (await new PostLiking(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Pictured("Answers already liked where another run committed the like first")
                .Yield(new(Guid.NewGuid(), postId))
            ).Match(
                _ => false,
                _ => false,
                alreadyLiked => true
            )
        );
    }
}
