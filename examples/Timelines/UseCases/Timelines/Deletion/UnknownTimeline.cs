using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>NoSuchTimeline, where the branch holds no timeline to delete; read by id, so the commit protects it.</summary>
public sealed class UnknownTimeline(IBranch branch)
    : CaseEnvelope<Deleted, OneOf<Deleted, NoSuchTimeline, Stale>>(
        async deleted =>
            new Missing<Timeline>()
                .Holds(
                    await branch.Entities<Timeline>()
                        .Entity(deleted.Id)
                ),
        deleted => new NoSuchTimeline(deleted.Id)
    );
