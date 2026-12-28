using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Unacceptable, where the member has no username.</summary>
public sealed class BlankUsername()
    : CraftEnvelope<Member, IOptional<OneOf<Member, Unacceptable, UsernameTaken>>>(
        new ConditionalCraft<Member, OneOf<Member, Unacceptable, UsernameTaken>>(
            member => string.IsNullOrWhiteSpace(member.Username),
            _ => new Unacceptable("A member needs a username.")
        )
    );
