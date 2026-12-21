using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The registration of a person as a member under a username, whatever its capitals and surrounding blanks.</summary>
public sealed class MemberRegistration(IBranch membership)
    : UseCaseEnvelope<MemberRegistration.Wish, OneOf<Member, Unacceptable, UsernameTaken>>(seed =>
        seed
            .Craft(new WishAsMember())
            .VerifiedAgainst(
                new BlankUsername(),
                new HeldUsername(membership)
            ).Effect(
                new InBranch<Member>(membership)
            )
            // The branch read the username as free, so a stale commit met another registration of it.
            .CraftOrElse(
                new Committed<Member>(membership),
                new UsernameTaken()
            )
    )
{
    /// <summary>A person's wish to join the network under a username.</summary>
    public sealed record Wish(string Username);
}
