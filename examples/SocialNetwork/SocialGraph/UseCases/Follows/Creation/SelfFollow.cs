using Eluvion.Craft;
using OneOf;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.UseCases;

namespace SocialNetwork.SocialGraph.UseCases.Follows.Creation;

/// <summary>Unacceptable, where the member wishes to follow themselves.</summary>
public sealed class SelfFollow()
    : CaseEnvelope<FollowCreation.Wish, OneOf<Follow, NoSuchMember, Unacceptable, AlreadyFollowed>>(
        wish => wish.FollowerId == wish.FollowedId,
        _ => new Unacceptable("Members cannot follow themselves.")
    );
