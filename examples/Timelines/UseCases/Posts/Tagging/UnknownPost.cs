using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>NoSuchPost, where the branch holds no post under the id; read by id, so the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch, Guid postId)
    : CaseEnvelope<OneOf<Tag, NoSuchPost, Unacceptable, Stale>>(
        async () =>
            new Missing<Post>()
                .Holds(
                    await branch.Entities<Post>()
                        .Entity(postId)
                ),
        new NoSuchPost(postId)
    );
