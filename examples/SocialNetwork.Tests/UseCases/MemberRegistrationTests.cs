using Eluvion.UseCase;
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
        await new MemberRegistration(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Makes the person a member")
            .Yield(new("grace"));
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
        Assert.Equal(
            "Grace",
            (await new MemberRegistration(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Keeps the username as it was spelled less the blanks around")
                .Yield(new("  Grace "))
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("grace"));
        Assert.True(
            (await new MemberRegistration(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers username taken when a member holds it")
                .Yield(new("grace"))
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("grace"));
        Assert.True(
            (await new MemberRegistration(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers username taken when a member holds it in other capitals")
                .Yield(new("GRACE"))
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("ödön"));
        Assert.True(
            (await new MemberRegistration(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers username taken when a member holds it in other capitals of another alphabet")
                .Yield(new("ÖDÖN"))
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("grace"));
        Assert.True(
            (await new MemberRegistration(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Answers username taken when a member holds it without the blanks around")
                .Yield(new(" grace  "))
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("grace"));
        await new MemberRegistration(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Keeps the member as they are when another asks for their username")
            .Yield(new("GRACE"));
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
            memory.Memorizing()
                .NewBranch()
        ).Yield(new("grace hopper"));
        Assert.True(
            (await new MemberRegistration(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Tells usernames apart by the blanks within")
                .Yield(new("gracehopper"))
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
        Assert.True(
            (await new MemberRegistration(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Is unacceptable when the username is blank")
                .Yield(new("   "))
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
        await new MemberRegistration(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Leaves no member when the username is blank")
            .Yield(new("   "));
        Assert.Empty(
            await memory.Entities<Member>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task AnswersUsernameTakenWhereAnotherRunCommittedTheUsernameFirst()
    {
        Assert.True(
            (await new MemberRegistration(
                new StaleAnsweringMemorizing(
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch()
            ).Pictured("Answers username taken where another run committed the username first")
                .Yield(new("grace"))
            ).Match(
                _ => false,
                _ => false,
                usernameTaken => true
            )
        );
    }
}
