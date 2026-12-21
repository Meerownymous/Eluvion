using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The member, committed with the branch, or UsernameTaken where the commit was stale.</summary>
// The branch read the username as free, so a stale commit met another registration of it.
public sealed class CommittedMember(IBranch branch)
    : CraftEnvelope<Member, OneOf<Member, Unacceptable, UsernameTaken>>(async member =>
        (
            await new Committed<Member>(branch)
                .Yield(member)
        ).Match(
            OneOf<Member, Unacceptable, UsernameTaken>.FromT0,
            _ => new UsernameTaken(member.Username)
        )
    );
