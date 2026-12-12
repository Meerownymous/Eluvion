using Apia;
using Apia.StandIn;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.Membership.UseCases.Members.Registration;

namespace SocialNetwork.Tests.UseCases;

public sealed class MemberRegistrationTests
{
    [Fact]
    public async Task MakesThePersonAMember()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield();
        Assert.Equal(["grace"], await memory.All<Member>().Select(member => member.Username).ToListAsync());
    }

    [Fact]
    public async Task KeepsTheUsernameAsItWasSpelledLessTheBlanksAround()
        => Assert.Equal(
            "Grace",
            (await new MemberRegistration(new("  Grace "), new StandInMemory(SocialNetworkIds.Of).Branches().Branch()).Yield()).AsT0.Username
        );

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsIt()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield();
        Assert.True((await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield()).IsT2);
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItInOtherCapitals()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield();
        Assert.True((await new MemberRegistration(new("GRACE"), memory.Branches().Branch()).Yield()).IsT2);
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItInOtherCapitalsOfAnotherAlphabet()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("ödön"), memory.Branches().Branch()).Yield();
        Assert.True((await new MemberRegistration(new("ÖDÖN"), memory.Branches().Branch()).Yield()).IsT2);
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItWithoutTheBlanksAround()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield();
        Assert.True((await new MemberRegistration(new(" grace  "), memory.Branches().Branch()).Yield()).IsT2);
    }

    [Fact]
    public async Task KeepsTheMemberAsTheyAreWhenAnotherAsksForTheirUsername()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace"), memory.Branches().Branch()).Yield();
        await new MemberRegistration(new("GRACE"), memory.Branches().Branch()).Yield();
        Assert.Equal(["grace"], await memory.All<Member>().Select(member => member.Username).ToListAsync());
    }

    [Fact]
    public async Task TellsUsernamesApartByTheBlanksWithin()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("grace hopper"), memory.Branches().Branch()).Yield();
        Assert.True((await new MemberRegistration(new("gracehopper"), memory.Branches().Branch()).Yield()).IsT0);
    }

    [Fact]
    public async Task IsUnacceptableWhenTheUsernameIsBlank()
        => Assert.True(
            (await new MemberRegistration(new("   "), new StandInMemory(SocialNetworkIds.Of).Branches().Branch()).Yield()).IsT1
        );

    [Fact]
    public async Task LeavesNoMemberWhenTheUsernameIsBlank()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new MemberRegistration(new("   "), memory.Branches().Branch()).Yield();
        Assert.Empty(await memory.All<Member>().ToListAsync());
    }

    [Fact]
    public async Task AnswersUsernameTakenWhereAnotherRunCommittedTheUsernameFirst()
        => Assert.True(
            (await new MemberRegistration(new("grace"), new StaleBranches(new StandInMemory(SocialNetworkIds.Of).Branches()).Branch()).Yield()).IsT2
        );
}
