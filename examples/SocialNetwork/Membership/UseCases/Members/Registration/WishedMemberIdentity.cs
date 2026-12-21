using System.Text;
using Apia.Identity;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The identity of a member, one for each username, whatever its capitals and surrounding blanks.</summary>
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
