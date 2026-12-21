using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>UsernameTaken, where the branch holds a member under the username; read by id, so the commit protects it.</summary>
public sealed class HeldUsername(IBranch branch, MemberRegistration.Wish wish)
    : CaseEnvelope<OneOf<Member, Unacceptable, UsernameTaken>>(
        async () =>
            !new Missing<Member>()
                .Holds(
                    await branch.Entities<Member>()
                        .Entity(
                            new WishedMemberIdentity()
                                .Of(wish)
                        )
                ),
        new UsernameTaken(wish.Username.Trim())
    );
