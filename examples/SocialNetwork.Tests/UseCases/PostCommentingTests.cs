using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using Apia.Test.Shared.Seeding;
using SocialNetwork.Tests.Scenarios;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Posts.Commenting;

namespace SocialNetwork.Tests.UseCases;

public sealed class PostCommentingTests
{
    [Fact]
    public async Task PutsTheCommentOfTheMemberUnderThePost()
    {
        var postId = Guid.NewGuid();
        var author = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        await new PostCommenting(new(author, postId, "Hi"), memory.Branches().Branch(), () => Noon.On(2)).Pictured("Puts the comment of the member under the post").Yield();
        Assert.Equal(
            [(postId, author, "Hi")],
            await memory.All<Comment>().Select(comment => (comment.PostId, comment.AuthorId, comment.Text)).ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
        => Assert.True(
            (await new PostCommenting(new(Guid.NewGuid(), Guid.NewGuid(), "Hi"), new StandInMemory(SocialNetworkIds.Of).Branches().Branch(), () => Noon.On(2)).Pictured("Answers no such post when there is none").Yield()).IsT1
        );

    [Fact]
    public async Task LeavesNoCommentWhenThereIsNoPost()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new PostCommenting(new(Guid.NewGuid(), Guid.NewGuid(), "Hi"), memory.Branches().Branch(), () => Noon.On(2)).Pictured("Leaves no comment when there is no post").Yield();
        Assert.Empty(await memory.All<Comment>().ToListAsync());
    }

    [Fact]
    public async Task IsUnacceptableWhenTheTextIsBlank()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        Assert.True(
            (await new PostCommenting(new(Guid.NewGuid(), postId, " "), memory.Branches().Branch(), () => Noon.On(2)).Pictured("Is unacceptable when the text is blank").Yield()).IsT2
        );
    }

    [Fact]
    public async Task NamesTheMissingPostBeforeTheBlankText()
        => Assert.True(
            (await new PostCommenting(new(Guid.NewGuid(), Guid.NewGuid(), " "), new StandInMemory(SocialNetworkIds.Of).Branches().Branch(), () => Noon.On(2)).Pictured("Names the missing post before the blank text").Yield()).IsT1
        );

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new GreetingPost(postId).Plant(memory);
        Assert.True(
            (await new PostCommenting(new(Guid.NewGuid(), postId, "Hi"), new StaleBranches(memory.Branches()).Branch(), () => Noon.On(2)).Pictured("Is stale where the commit is stale").Yield()).IsT3
        );
    }
}
