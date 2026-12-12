using Eluvion.Seed;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Unacceptable, where the wish names no username.</summary>
public sealed class BlankUsername(MemberRegistration.Wish wish)
    : CaseEnvelope<OneOf<Member, Unacceptable, UsernameTaken>>(
        () => string.IsNullOrWhiteSpace(wish.Username),
        new Unacceptable("A member needs a username.")
    );
