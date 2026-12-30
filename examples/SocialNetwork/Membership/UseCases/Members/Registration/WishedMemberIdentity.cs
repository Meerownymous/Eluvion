using System.Text;
using Apia.Identity;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Identity of a member, unique for each username, ignoring capitals and surrounding blanks.</summary>
public sealed class WishedMemberIdentity() : IdentityEnvelope<MemberRegistration.Wish>(
    new AsIdentity<MemberRegistration.Wish>(wish =>
        new BytesIdentity()
            .Of(
                Encoding.UTF8.GetBytes(
                    wish.Username.Trim()
                        .ToUpperInvariant()
                )
            )
    )
);
