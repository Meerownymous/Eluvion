using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>NoSuchMember, where the branch holds no member under the id; read by id, so the commit protects it.</summary>
public sealed class UnknownMember(IBranch branch, Guid memberId)
    : CaseEnvelope<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        async () =>
            new Missing<Member>()
                .Holds(
                    await branch.Entity<Member>(memberId)
                ),
        new NoSuchMember(memberId)
    );
