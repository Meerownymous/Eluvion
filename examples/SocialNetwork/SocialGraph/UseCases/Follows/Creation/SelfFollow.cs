using Eluvion.Seed;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Unacceptable, where the member wishes to follow themselves.</summary>
public sealed class SelfFollow(FollowCreation.Wish wish)
    : CaseEnvelope<OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        () => wish.FollowerId == wish.FollowedId,
        new Unacceptable("Members cannot follow themselves.")
    );
