using Apia.Memory;
using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>The posts of the timeline that was found, with their labels, newest first.</summary>
public sealed class LabelledPostsOfTimeline(IRecall recall, Guid timelineId)
    : CraftEnvelope<OneOf<Timeline, NotFound>, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(async _ =>
        OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>.FromT0(
            await recall.Aggregate(
                new PostsAndLabelsQuery(
                    new PostsByTimelineQuery(timelineId)
                )
            )
                .ToListAsync()
        )
    );
