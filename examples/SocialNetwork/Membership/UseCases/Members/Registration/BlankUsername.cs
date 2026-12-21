using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Unacceptable, where the member has no username.</summary>
public sealed class BlankUsername()
    : CaseEnvelope<Member, OneOf<Member, Unacceptable, UsernameTaken>>(
        member => string.IsNullOrWhiteSpace(member.Username),
        _ => new Unacceptable("A member needs a username.")
    );
