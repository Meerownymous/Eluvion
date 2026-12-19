using Eluvion.Seed;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The member the wish asks for, under the id its username gives it and the username less its surrounding blanks.</summary>
public sealed class WishedMember(MemberRegistration.Wish wish) : SeedEnvelope<Member>(() =>
    Task.FromResult(
        new Member(
            new MemberIdFromUsername()
                .Of(wish),
            wish.Username.Trim()
        )
    )
);
