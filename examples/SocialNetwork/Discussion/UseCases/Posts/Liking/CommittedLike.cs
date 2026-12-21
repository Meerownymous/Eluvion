using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>The like, committed with the branch, or AlreadyLiked where the commit was stale.</summary>
// A post stays as it was posted, so a stale commit met the same like from elsewhere.
public sealed class CommittedLike(IBranch branch) : CraftEnvelope<Like, OneOf<Like, NoSuchPost, AlreadyLiked>>(async like =>
    (
        await new Committed<Like>(branch)
            .Yield(like)
    ).Match(
        OneOf<Like, NoSuchPost, AlreadyLiked>.FromT0,
        _ => new AlreadyLiked(like.PostId)
    )
);
