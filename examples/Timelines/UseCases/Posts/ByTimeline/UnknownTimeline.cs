using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using Timelines.Memory;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>NoSuchTimeline, where the recall found no timeline under the id.</summary>
public sealed class UnknownTimeline(Guid timelineId)
    : CaseEnvelope<OneOf<Timeline, NotFound>, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(
        new Missing<Timeline>(),
        new NoSuchTimeline(timelineId)
    );
