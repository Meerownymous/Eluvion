using Eluvion.Pictures;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Makes the person a member");
        await new MemberRegistration(
            new("grace"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            ["grace"],
            await memory.Entities<Member>()
                .All()
                .Select(member => member.Username)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task KeepsTheUsernameAsItWasSpelledLessTheBlanksAround()
    {
        using var picture = new Pictured("Keeps the username as it was spelled less the blanks around");
        Assert.Equal(
            "Grace",
            (await new MemberRegistration(
                new("  Grace "),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                member => member.Username,
                _ => "",
                _ => ""
            )
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsIt()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("grace"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers username taken when a member holds it");
        Assert.True(
            (await new MemberRegistration(
                new("grace"),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItInOtherCapitals()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("grace"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers username taken when a member holds it in other capitals");
        Assert.True(
            (await new MemberRegistration(
                new("GRACE"),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItInOtherCapitalsOfAnotherAlphabet()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("ödön"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers username taken when a member holds it in other capitals of another alphabet");
        Assert.True(
            (await new MemberRegistration(
                new("ÖDÖN"),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhenAMemberHoldsItWithoutTheBlanksAround()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("grace"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Answers username taken when a member holds it without the blanks around");
        Assert.True(
            (await new MemberRegistration(
                new(" grace  "),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }

    [Fact]
    public async Task KeepsTheMemberAsTheyAreWhenAnotherAsksForTheirUsername()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("grace"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Keeps the member as they are when another asks for their username");
        await new MemberRegistration(
            new("GRACE"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            ["grace"],
            await memory.Entities<Member>()
                .All()
                .Select(member => member.Username)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task TellsUsernamesApartByTheBlanksWithin()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        await new MemberRegistration(
            new("grace hopper"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Tells usernames apart by the blanks within");
        Assert.True(
            (await new MemberRegistration(
                new("gracehopper"),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                member => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsUnacceptableWhenTheUsernameIsBlank()
    {
        using var picture = new Pictured("Is unacceptable when the username is blank");
        Assert.True(
            (await new MemberRegistration(
                new("   "),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoMemberWhenTheUsernameIsBlank()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Leaves no member when the username is blank");
        await new MemberRegistration(
            new("   "),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Member>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhereAnotherRunCommittedTheUsernameFirst()
    {
        using var picture = new Pictured("Answers username taken where another run committed the username first");
        Assert.True(
            (await new MemberRegistration(
                new("grace"),
                new StaleAnsweringMemorizing(
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }
}
