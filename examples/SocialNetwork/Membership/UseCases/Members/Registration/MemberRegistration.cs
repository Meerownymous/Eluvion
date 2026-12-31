using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Refusal;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Tonga;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Use case that registers a person under a username, where names that only differ in capitals or surrounding blanks count as the same.</summary>
public sealed class MemberRegistration(IBranch membership)
    : UseCaseEnvelope<MemberRegistration.Wish, OneOf<Member, Unacceptable, Conflict>>(seed =>
        seed
            .Craft(new WishAsMember())
            .VerifiedAgainst(new BlankUsername(), new HeldUsername(membership))
            .Effect(new InBranch<Member>(membership))
            .CraftOrElse(new Committed<Member>(membership), (member, _) => new Conflict($"The username {member.Username} is taken."))
    )
{
    /// <summary>Wish of a person to join the network under a username.</summary>
    public sealed record Wish(string Username);
}
