using Apia.Memory;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>The posts of the timeline wished for, with their labels, newest first.</summary>
public sealed class LabelledPostsOfTimeline(IRecall recall)
    : CraftEnvelope<PostsByTimeline.Wish, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(async wish =>
        OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>.FromT0(
            await recall.Aggregate(
                new PostsAndLabelsQuery(
                    new PostsByTimelineQuery(wish.TimelineId)
                )
            ).ToListAsync()
        )
    );
