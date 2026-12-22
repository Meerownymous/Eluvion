using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using Apia.StandIn.Seeding;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        using var picture = new Pictured("Puts the comment of the member under the post");
        await new PostCommenting(
            new(author, postId, "Hi"),
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        Assert.Equal(
            [(postId, author, "Hi")],
            await memory.Entities<Comment>()
                .All()
                .Select(comment => (comment.PostId, comment.AuthorId, comment.Text))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersNoSuchPostWhenThereIsNone()
    {
        using var picture = new Pictured("Answers no such post when there is none");
        Assert.True(
            (await new PostCommenting(
                new(Guid.NewGuid(), Guid.NewGuid(), "Hi"),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoCommentWhenThereIsNoPost()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Leaves no comment when there is no post");
        await new PostCommenting(
            new(Guid.NewGuid(), Guid.NewGuid(), "Hi"),
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Comment>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWhenTheTextIsBlank()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        using var picture = new Pictured("Is unacceptable when the text is blank");
        Assert.True(
            (await new PostCommenting(
                new(Guid.NewGuid(), postId, " "),
                memory.Memorizing()
                    .NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task NamesTheMissingPostBeforeTheBlankText()
    {
        using var picture = new Pictured("Names the missing post before the blank text");
        Assert.True(
            (await new PostCommenting(
                new(Guid.NewGuid(), Guid.NewGuid(), " "),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new PostCommenting(
                new(Guid.NewGuid(), postId, "Hi"),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
