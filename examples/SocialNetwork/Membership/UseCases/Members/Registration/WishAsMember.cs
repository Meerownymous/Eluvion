using Eluvion.Craft;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The member the wish asks for, under the id its username gives it and the username less its surrounding blanks.</summary>
public sealed class WishAsMember() : CraftEnvelope<MemberRegistration.Wish, Member>(wish =>
    new Member(
        new WishedMemberIdentity()
            .Of(wish),
        wish.Username.Trim()
    )
);
