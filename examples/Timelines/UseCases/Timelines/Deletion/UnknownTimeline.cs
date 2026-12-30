using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>NoSuchTimeline if the branch doesn't have the timeline to delete, read by id so that the commit protects it.</summary>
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
