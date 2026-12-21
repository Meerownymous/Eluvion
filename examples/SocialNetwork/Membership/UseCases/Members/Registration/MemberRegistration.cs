using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>The registration of a person as a member under a username, whatever its capitals and surrounding blanks.</summary>
public sealed class MemberRegistration(MemberRegistration.Wish wish, IBranch membership)
    : UseCaseEnvelope<OneOf<Member, Unacceptable, UsernameTaken>>(
        wish.AsSeed()
            .Craft(new WishAsMember())
            .VerifiedAgainst(
                new BlankUsername(wish),
                new HeldUsername(membership, wish)
            ).Effect(
                new InBranch<Member>(membership)
            )
            // The branch read the username as free, so a stale commit met another registration of it.
            .CraftOrElse(
                new Committed<Member>(membership),
                new UsernameTaken(wish.Username.Trim())
            )
    )
{
    /// <summary>A person's wish to join the network under a username.</summary>
    public sealed record Wish(string Username);
}
