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
        using var picture = new Pictured("Makes the member a follower of the other");
        await new FollowCreation(
            new(follower, ada.MemberId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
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
            new(grace.MemberId, ada.MemberId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers the follow when the followed member follows back");
        Assert.True(
            (await new FollowCreation(
                new(ada.MemberId, grace.MemberId),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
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
        using var picture = new Pictured("Answers no such member when nobody has the id");
        Assert.True(
            (await new FollowCreation(
                new(Guid.NewGuid(), Guid.NewGuid()),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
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
        using var picture = new Pictured("Leaves no follow when nobody has the id");
        await new FollowCreation(
            new(Guid.NewGuid(), Guid.NewGuid()),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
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
        using var picture = new Pictured("Is unacceptable when members follow themselves");
        Assert.True(
            (await new FollowCreation(
                new(ada.MemberId, ada.MemberId),
                memory.Memorizing()
                    .NewBranch()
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
    public async Task LeavesNoFollowWhenMembersFollowThemselves()
    {
        var ada = new Member(Guid.NewGuid(), "ada");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Member>(ada)
            .Plant(memory);
        using var picture = new Pictured("Leaves no follow when members follow themselves");
        await new FollowCreation(
            new(ada.MemberId, ada.MemberId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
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
        var wish = new FollowCreation.Wish(Guid.NewGuid(), ada.MemberId);
        await new FollowCreation(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers already followed when the member follows again");
        Assert.True(
            (await new FollowCreation(
                wish,
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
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
        var wish = new FollowCreation.Wish(Guid.NewGuid(), ada.MemberId);
        await new FollowCreation(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Keeps one follow when the member follows again");
        await new FollowCreation(
            wish,
            memory.Memorizing()
                .NewBranch()
        ).Yield();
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
        using var picture = new Pictured("Answers already followed where another run committed the follow first");
        Assert.True(
            (await new FollowCreation(
                new(Guid.NewGuid(), ada.MemberId),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                alreadyFollowed => true
            )
        );
    }
}
