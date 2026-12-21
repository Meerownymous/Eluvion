using Eluvion.UseCase;
using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using Apia.StandIn.Seeding;
using SocialNetwork.Tests.Scenarios;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.SocialGraph.UseCases.Follows;
using SocialNetwork.SocialGraph.UseCases.Follows.Creation;

namespace SocialNetwork.Tests.UseCases;

public sealed class FollowCreationTests
{
    [Fact]
    public async Task MakesTheMemberAFollowerOfTheOther()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var follower = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Makes the member a follower of the other")
            .Yield(new(follower, ada.MemberId));
        Assert.Equal(
            [(follower, ada.MemberId)],
            await memory.Entities<Follow>()
                .All()
                .Select(follow => (follow.FollowerId, follow.FollowedId))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersTheFollowWhenTheFollowedMemberFollowsBack()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var grace = new Member(Guid.NewGuid(), "grace");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Member>(ada),
            new Seed<Member>(grace)
        ).Plant(memory);
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(grace.MemberId, ada.MemberId));
        Assert.True(
            (await new FollowCreation(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers the follow when the followed member follows back")
                .Yield(new(ada.MemberId, grace.MemberId))
            ).Match(
                follow => true,
                _ => false,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task AnswersNoSuchMemberWhenNobodyHasTheId()
    {
        Assert.True(
            (await new FollowCreation(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Answers no such member when nobody has the id")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid()))
            ).Match(
                _ => false,
                noSuchMember => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoFollowWhenNobodyHasTheId()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Leaves no follow when nobody has the id")
            .Yield(new(Guid.NewGuid(), Guid.NewGuid()));
        Assert.Empty(
            await memory.Entities<Follow>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWhenMembersFollowThemselves()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        Assert.True(
            (await new FollowCreation(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Is unacceptable when members follow themselves")
                .Yield(new(ada.MemberId, ada.MemberId))
            ).Match(
                _ => false,
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoFollowWhenMembersFollowThemselves()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Leaves no follow when members follow themselves")
            .Yield(new(ada.MemberId, ada.MemberId));
        Assert.Empty(
            await memory.Entities<Follow>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersAlreadyFollowedWhenTheMemberFollowsAgain()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        var followerId = Guid.NewGuid();
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(followerId, ada.MemberId));
        Assert.True(
            (await new FollowCreation(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers already followed when the member follows again")
                .Yield(new(followerId, ada.MemberId))
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                alreadyFollowed => true
            )
        );
    }

    [Fact]
    public async Task KeepsOneFollowWhenTheMemberFollowsAgain()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        var followerId = Guid.NewGuid();
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Yield(new(followerId, ada.MemberId));
        await new FollowCreation(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Keeps one follow when the member follows again")
            .Yield(new(followerId, ada.MemberId));
        Assert.Equal(
            1,
            await memory.Entities<Follow>()
                .All()
                .CountAsync()
        );
    }

    [Fact]
    public async Task AnswersAlreadyFollowedWhereAnotherRunCommittedTheFollowFirst()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        Assert.True(
            (await new FollowCreation(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Pictured("Answers already followed where another run committed the follow first")
                .Yield(new(Guid.NewGuid(), ada.MemberId))
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                alreadyFollowed => true
            )
        );
    }
}
