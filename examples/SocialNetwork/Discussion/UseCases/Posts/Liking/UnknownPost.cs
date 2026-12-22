using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Likes;

namespace SocialNetwork.Discussion.UseCases.Posts.Liking;

/// <summary>NoSuchPost, where the branch holds no post the like is of, read by id for the commit to protect it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CaseEnvelope<Like, OneOf<Like, NoSuchPost, AlreadyLiked>>(
        async like =>
            new Missing<Post>()
                .Holds(
                    await branch.Entities<Post>()
                        .Entity(like.PostId)
                ),
        like => new NoSuchPost(like.PostId)
    );
