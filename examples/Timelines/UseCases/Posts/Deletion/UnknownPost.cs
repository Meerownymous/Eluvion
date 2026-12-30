using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>NoSuchPost if the branch doesn't have the post to delete, read by id so that the commit protects it.</summary>
public sealed class UnknownPost(IBranch branch)
    : CraftEnvelope<Deleted, IOptional<OneOf<Deleted, NoSuchPost, Stale>>>(
        new ConditionalCraft<Deleted, OneOf<Deleted, NoSuchPost, Stale>>(
            async deleted =>
                new Missing<Post>()
                    .Holds(
                        await branch.Entities<Post>()
                            .Entity(deleted.Id)
                    ),
            deleted => new NoSuchPost(deleted.Id)
        )
    );
