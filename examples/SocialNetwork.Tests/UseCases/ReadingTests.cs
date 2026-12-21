using Eluvion.Pictures;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new GreetingPost(
                postId,
                new BelongingComment(
                    "later",
                    3.AtNoon()
                ),
                new BelongingComment(
                    "sooner",
                    2.AtNoon()
                )
            ),
            new GreetingPost(
                Guid.NewGuid(),
                new BelongingComment(
                    "elsewhere",
                    2.AtNoon()
                )
            )
        ).Plant(memory);
        using var picture = new Pictured("Lists the comments on the post oldest first");
        Assert.Equal(
            ["sooner", "later"],
            (await new CommentsByPost(new(postId), memory.Recall())
                .Yield()
            ).Match(
                comments => comments.Select(comment => comment.Text),
                _ => []
            )
        );
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
    {
        using var picture = new Pictured("Answers no such post when there is none");
        Assert.True(
            (await new CommentsByPost(
                new(Guid.NewGuid()),
                new StandInMemory(new BlueprintIdentity())
                    .Recall()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true
            )
        );
    }
}

public sealed class LikeCountByPostTests
{
    [Fact]
    public async Task CountsTheLikesOfThePost()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new GreetingPost(
                postId,
                new BelongingLikes(2)
            ),
            new GreetingPost(
                Guid.NewGuid(),
                new BelongingLikes(1)
            )
        ).Plant(memory);
        using var picture = new Pictured("Counts the likes of the post");
        Assert.Equal(
            2,
            await new LikeCountByPost(new(postId), memory.Recall())
                .Yield()
        );
    }
}

public sealed class FollowerCountByMemberTests
{
    [Fact]
    public async Task CountsEveryFollowerOfTheMember()
    {
        var ada = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), Guid.NewGuid(), ada)
            ),
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), Guid.NewGuid(), ada)
            ),
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), ada, Guid.NewGuid())
            )
        ).Plant(memory);
        using var picture = new Pictured("Counts every follower of the member");
        Assert.Equal(
            2,
            await new FollowerCountByMember(new(ada), memory.Recall())
                .Yield()
        );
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), reader, ada)
            ),
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), reader, grace)
            ),
            new Seed<Post>(
                new Post(
                    Guid.NewGuid(),
                    ada,
                    "ada's",
                    2.AtNoon()
                )
            ),
            new Seed<Post>(
                new Post(
                    Guid.NewGuid(),
                    grace,
                    "grace's",
                    3.AtNoon()
                )
            )
        ).Plant(memory);
        using var picture = new Pictured("Lists the posts of everyone the member follows newest first");
        Assert.Equal(
            ["grace's", "ada's"],
            (await new FeedByMember(new(reader), memory.Recall())
                .Yield()
            ).Select(post => post.Text)
        );
    }

    [Fact]
    public async Task LeavesOutThePostsOfEveryoneElse()
    {
        var reader = Guid.NewGuid();
var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Post>(
            new Post(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "other's",
                2.AtNoon()
            )
        ).Plant(memory);
        using var picture = new Pictured("Leaves out the posts of everyone else");
        Assert.Empty(
            await new FeedByMember(new(reader), memory.Recall())
                .Yield()
        );
    }

    [Fact]
    public async Task LeavesOutWhomTheMemberFollows()
    {
        var reader = Guid.NewGuid();
        var ada = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Follow>(
                new Follow(Guid.NewGuid(), ada, reader)
            ),
            new Seed<Post>(
                new Post(
                    Guid.NewGuid(),
                    ada,
                    "ada's",
                    2.AtNoon()
                )
            )
        ).Plant(memory);
        using var picture = new Pictured("Leaves out whom the member follows");
        Assert.Empty(
            await new FeedByMember(new(reader), memory.Recall())
                .Yield()
        );
    }
}
