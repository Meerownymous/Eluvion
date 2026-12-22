using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>UsernameTaken, where the branch holds a member under the username, read by id for the commit to protect it.</summary>
public sealed class HeldUsername(IBranch branch)
    : CaseEnvelope<Member, OneOf<Member, Unacceptable, UsernameTaken>>(
        async member =>
            !new Missing<Member>()
                .Holds(
                    await branch.Entities<Member>()
                        .Entity(member.MemberId)
                ),
        member => new UsernameTaken(member.Username)
    );
