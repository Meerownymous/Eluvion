using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.UseCases;

namespace SocialNetwork.Membership.UseCases.Members.Registration;

/// <summary>Makes a person a member under a username, whatever its capitals and surrounding blanks.</summary>
public sealed class MemberRegistration(MemberRegistration.Wish wish, IBranch membership)
    : SeedEnvelope<OneOf<Member, Unacceptable, UsernameTaken>>(
        new WishedMember(wish)
            .VerifiedAgainst(
                new BlankUsername(wish),
                new HeldUsername(membership, wish)
            )
            .Effect(
                new InBranch<Member>(membership)
            )
            // The branch read the username as free, so a stale commit met another registration of it.
            .Craft(
                new Committed<Member, Unacceptable, UsernameTaken>(
                    membership,
                    new UsernameTaken(wish.Username.Trim())
                )
            )
    )
{
    /// <summary>A person's wish to join the network under a username.</summary>
    public sealed record Wish(string Username);
}
