using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>UsernameTaken if the branch already has a member with this username, read by id so that the commit protects it.</summary>
public sealed class HeldUsername(IBranch branch)
    : CraftEnvelope<Member, IOptional<OneOf<Member, Unacceptable, UsernameTaken>>>(
        new ConditionalCraft<Member, OneOf<Member, Unacceptable, UsernameTaken>>(
            async member =>
                !new Missing<Member>()
                    .Holds(
                        await branch.Entities<Member>()
                            .Entity(member.MemberId)
                    ),
            member => new UsernameTaken(member.Username)
        )
    );
