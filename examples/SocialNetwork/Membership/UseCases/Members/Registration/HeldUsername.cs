using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Tonga;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Conflict if the branch already has a member with this username, read by id so that the commit protects it.</summary>
public sealed class HeldUsername(IBranch branch)
    : CraftEnvelope<Member, IOptional<OneOf<Member, Unacceptable, Conflict>>>(
        new ConditionalCraft<Member, OneOf<Member, Unacceptable, Conflict>>(
            async member =>
                !new Missing<Member>()
                    .Holds(
                        await branch.Entities<Member>()
                            .Entity(member.MemberId)
                    ),
            member => new Conflict($"The username {member.Username} is taken.")
        )
    );
