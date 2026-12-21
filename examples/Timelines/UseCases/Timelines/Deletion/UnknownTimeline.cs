using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>NoSuchTimeline, where the branch holds no timeline under the id; read by id, so the commit protects it.</summary>
public sealed class UnknownTimeline(IBranch branch, Guid timelineId)
    : CaseEnvelope<OneOf<Deleted, NoSuchTimeline, Stale>>(
        async () =>
            new Missing<Timeline>()
                .Holds(
                    await branch.Entities<Timeline>()
                        .Entity(timelineId)
                ),
        new NoSuchTimeline(timelineId)
    );
