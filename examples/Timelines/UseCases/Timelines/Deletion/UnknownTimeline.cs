using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>NoSuchTimeline, where the branch holds no timeline to delete, read by id for the commit to protect it.</summary>
public sealed class UnknownTimeline(IBranch branch)
    : CraftEnvelope<Deleted, IOptional<OneOf<Deleted, NoSuchTimeline, Stale>>>(
        new ConditionalCraft<Deleted, OneOf<Deleted, NoSuchTimeline, Stale>>(
            async deleted =>
                new Missing<Timeline>()
                    .Holds(
                        await branch.Entities<Timeline>()
                            .Entity(deleted.Id)
                    ),
            deleted => new NoSuchTimeline(deleted.Id)
        )
    );
