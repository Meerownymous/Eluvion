using Eluvion.Craft;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Member that the wish asks for, with an id made from the username and with surrounding blanks trimmed.</summary>
public sealed class WishAsMember() : CraftEnvelope<MemberRegistration.Wish, Member>(wish =>
    new Member(
        new WishedMemberIdentity()
            .Of(wish),
        wish.Username.Trim()
    )
);
