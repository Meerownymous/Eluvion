using Apia;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>NoSuchTimeline, where the branch holds no timeline under the id; read by id, so the commit protects it.</summary>
public sealed class UnknownTimeline(IBranch branch, Guid timelineId)
    : CaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        async () =>
            new Missing<Timeline>()
                .Holds(
                    await branch.Entities<Timeline>()
                        .Entity(timelineId)
                ),
        new NoSuchTimeline(timelineId)
    );
