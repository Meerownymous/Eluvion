using Eluvion.UseCase;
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
        await new PostCommenting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Pictured("Puts the comment of the member under the post")
            .Yield(new(author, postId, "Hi"));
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
        Assert.True(
            (await new PostCommenting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Answers no such post when there is none")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), "Hi"))
            ).Match(_ => false, noSuchPost => true, _ => false, _ => false)
        );
    }

    [Fact]
    public async Task LeavesNoCommentWhenThereIsNoPost()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PostCommenting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(2)
                    .Value()
        ).Pictured("Leaves no comment when there is no post")
            .Yield(new(Guid.NewGuid(), Guid.NewGuid(), "Hi"));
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
        Assert.True(
            (await new PostCommenting(
                memory.Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Is unacceptable when the text is blank")
                .Yield(new(Guid.NewGuid(), postId, " "))
            ).Match(_ => false, _ => false, unacceptable => true, _ => false)
        );
    }

    [Fact]
    public async Task NamesTheMissingPostBeforeTheBlankText()
    {
        Assert.True(
            (await new PostCommenting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Names the missing post before the blank text")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), " "))
            ).Match(_ => false, noSuchPost => true, _ => false, _ => false)
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new GreetingPost(postId)
            .Plant(memory);
        Assert.True(
            (await new PostCommenting(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () =>
                    new JanuaryNoon(2)
                        .Value()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(Guid.NewGuid(), postId, "Hi"))
            ).Match(_ => false, _ => false, _ => false, stale => true)
        );
    }
}
