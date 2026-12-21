using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>NoSuchPost, where the branch holds no post to delete; read by id, so the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CaseEnvelope<Deleted, OneOf<Deleted, NoSuchPost, Stale>>(
        async deleted =>
            new Missing<Post>()
                .Holds(
                    await branch.Entities<Post>()
                        .Entity(deleted.Id)
                ),
        deleted => new NoSuchPost(deleted.Id)
    );
