using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>NoSuchPost, where the branch holds no post under the id; read by id, so the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch, Guid postId)
    : CaseEnvelope<OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(
        async () =>
            new Missing<Post>()
                .Holds(
                    await branch.Entities<Post>()
                        .Entity(postId)
                ),
        new NoSuchPost(postId)
    );
