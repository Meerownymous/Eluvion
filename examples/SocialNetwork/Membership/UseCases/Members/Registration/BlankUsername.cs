using Eluvion.Craft;
using OneOf;
using Replycate;
using Tonga;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Unacceptable if the member has no username.</summary>
public sealed class BlankUsername()
    : CraftEnvelope<Member, IOptional<OneOf<Member, Unacceptable, Conflict>>>(
        new ConditionalCraft<Member, OneOf<Member, Unacceptable, Conflict>>(
            member => string.IsNullOrWhiteSpace(member.Username),
            _ => new Unacceptable("A member needs a username.")
        )
    );
