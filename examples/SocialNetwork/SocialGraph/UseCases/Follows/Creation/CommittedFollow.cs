using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>The follow, committed with the branch, or AlreadyFollowed where the commit was stale.</summary>
// A member stays once registered, so a stale commit met the same follow from elsewhere.
public sealed class CommittedFollow(IBranch branch)
    : CraftEnvelope<Follow, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(async follow =>
        (
            await new Committed<Follow>(branch)
                .Yield(follow)
        ).Match(
            OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>.FromT0,
            _ => new AlreadyFollowed(follow.FollowedId)
        )
    );
